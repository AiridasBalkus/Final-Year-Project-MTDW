using System.Collections.Generic;
using UnityEngine;

// Owns the enemy's state machine. States read config, target and components through this.
[RequireComponent(typeof(EnemyMotor), typeof(CombatStats), typeof(HitResolver))]
[RequireComponent(typeof(Stamina), typeof(EnemyWindUpCue))]
public class EnemyBrain : MonoBehaviour
{
    public EnemyConfig config;
    public CombatStats target;
    public Transform[] patrolPoints; // optional, idles at spawn if empty

    public EnemyMotor Motor { get; private set; }
    public Animator Animator { get; private set; }
    public HitResolver Resolver { get; private set; }
    public Stamina Stamina { get; private set; }
    public EnemyWindUpCue Cue { get; private set; }
    public Vector3 SpawnPoint { get; private set; }
    public Quaternion SpawnRotation { get; private set; }
    public float WalkSpeed => baseWalkSpeed * MoveSpeedMult; // m/s
    public float RunSpeed => baseRunSpeed * MoveSpeedMult;
    public string StatePath => machine.Path;

    // boss only, null/1 for regular enemies
    public BossConfig Boss { get; private set; }
    public int Phase { get; private set; } = 1;
    public List<EnemyAttack> Attacks => Phase == 2 ? Boss.phase2Attacks : config.attacks;
    public float AttackSpeedMult => Phase == 2 ? Boss.phase2AttackSpeedMult : 1f;
    public float RecoverMult => Phase == 2 ? Boss.phase2RecoverMult : 1f;
    float MoveSpeedMult => Phase == 2 ? Boss.phase2MoveSpeedMult : 1f;

    public State Idle { get; private set; }
    public State Alert { get; private set; }
    public State Chase { get; private set; }
    public State Return { get; private set; }
    public EnemyCombatState Combat { get; private set; }
    public State Staggered { get; private set; }
    public State Dead { get; private set; }
    public BossPhaseTransitionState PhaseTransition { get; private set; } // boss only

    static readonly List<EnemyBrain> active = new List<EnemyBrain>();

    readonly StateMachine machine = new StateMachine();
    CombatStats stats;
    PlayerNoise targetNoise;
    float baseWalkSpeed, baseRunSpeed; // rolled per instance
    float[] attackReadyAt; // cooldowns, per attack in Attacks
    float leashIgnoredUntil;
    float attackEndedAt = -100f;
    readonly Queue<float> recentHits = new Queue<float>(); // times of hits taken outside an attack, for retaliation

    void Awake()
    {
        Motor = GetComponent<EnemyMotor>();
        Animator = GetComponent<Animator>();
        Resolver = GetComponent<HitResolver>();
        Stamina = GetComponent<Stamina>();
        Cue = GetComponent<EnemyWindUpCue>();
        stats = GetComponent<CombatStats>();
        targetNoise = target.GetComponent<PlayerNoise>();
        SpawnPoint = transform.position;
        SpawnRotation = transform.rotation;
        Boss = config as BossConfig;
        attackReadyAt = new float[Attacks.Count];

        // so two enemies of the same type don't move identically
        baseWalkSpeed = Random.Range(config.walkSpeedMin, config.walkSpeedMax);
        baseRunSpeed = Random.Range(config.runSpeedMin, config.runSpeedMax);
        Motor.Acceleration = config.acceleration;
        Motor.LungeTarget = target.transform;
        Motor.LungeStopDistance = config.minDistance;
        Debug.Log($"[Enemy] {name} speeds walk {WalkSpeed:F2} run {RunSpeed:F2}");

        Idle = new EnemyIdleState(this);
        Alert = new EnemyAlertState(this);
        Chase = new EnemyChaseState(this);
        Return = new EnemyReturnState(this);
        Combat = new EnemyCombatState(this);
        Staggered = new EnemyStaggeredState(this);
        Dead = new EnemyDeadState(this);
        if (Boss != null) PhaseTransition = new BossPhaseTransitionState(this);
    }

    void OnEnable()
    {
        active.Add(this);
        stats.Damaged += OnDamaged;
        stats.PoiseDamaged += OnPoiseDamaged;
        stats.Died += OnDied;
        target.Died += OnTargetDied;
    }

    void OnDisable()
    {
        active.Remove(this);
        stats.Damaged -= OnDamaged;
        stats.PoiseDamaged -= OnPoiseDamaged;
        stats.Died -= OnDied;
        target.Died -= OnTargetDied;
    }

    void Start()
    {
        machine.Change(Idle);
    }

    void Update()
    {
        machine.Tick();
    }

    public void ChangeState(State next)
    {
        machine.Change(next);
    }

    // like a fresh spawn: alive at the spawn point, full health/poise/stamina, idle. Used when the player respawns
    public void ResetToSpawn()
    {
        machine.ExitCurrent();
        Motor.Warp(SpawnPoint, SpawnRotation);
        stats.RestoreAll();
        Stamina.Refill();
        Cue.Off();
        Phase = 1;
        attackReadyAt = new float[Attacks.Count];
        recentHits.Clear();
        leashIgnoredUntil = 0f;
        GetComponent<LockOnTarget>().enabled = true;
        GetComponent<Collider>().enabled = true;
        Animator.Rebind();
        Animator.Update(0f);
        machine.Change(Idle);
    }

    // boss: started by BossFight, it never notices the player itself
    public void Engage()
    {
        Debug.Log($"[Enemy] {name} engaged");
        ChangeState(Alert);
    }

    public void EnterPhase2()
    {
        Phase = 2;
        attackReadyAt = new float[Attacks.Count];
        Debug.Log($"[Enemy] {name} phase 2");
    }

    void OnDamaged(int amount)
    {
        // hits during the roar only do damage; the hit that crosses the threshold starts it
        if (InPhaseTransition) return;
        if (Boss != null && Phase == 1 && !stats.IsDead && stats.Health <= stats.MaxHealth * Boss.phaseThreshold)
        {
            ChangeState(PhaseTransition);
            return;
        }

        // getting hit from behind still wakes it up
        if (machine.Current == Idle)
        {
            ChangeState(Alert);
        }
        else if (machine.Current == Return)
        {
            // the grace stops it leashing straight back when hit right at the leash edge
            leashIgnoredUntil = Time.time + config.provokedLeashGrace;
            Debug.Log($"[Enemy] {name} provoked while returning");
            ChangeState(Chase);
        }

        CountHitForRetaliation();
    }

    // runs before the hit's poise damage, so a hit that also breaks poise staggers it out of the retaliation
    void CountHitForRetaliation()
    {
        if (config.retaliateHits <= 0 || InAttack || machine.Current == Staggered || machine.Current == Dead) return;

        recentHits.Enqueue(Time.time);
        while (Time.time - recentHits.Peek() > config.retaliateWindow) recentHits.Dequeue();
        if (recentHits.Count < config.retaliateHits) return;

        recentHits.Clear();
        Debug.Log($"[Enemy] {name} retaliates ({config.retaliateHits} hits in {config.retaliateWindow:F1} s)");
        if (machine.Current != Combat) ChangeState(Combat);
        Combat.StartAttack(config.retaliateAttack);
    }

    // changing state exits Attack, which cancels the swing and its glow
    void OnPoiseDamaged(bool broke)
    {
        if (!broke || machine.Current == Dead || InPhaseTransition) return;

        if (InAttack && CurrentAttack.hyperArmour)
        {
            Debug.Log($"[Enemy] {name} poise broken, hyper armour keeps {CurrentAttack.name} going");
            return;
        }

        Debug.Log(InAttack ? $"[Enemy] {name} staggered, attack cancelled" : $"[Enemy] {name} staggered");
        recentHits.Clear();
        ChangeState(Staggered);
    }

    AttackData CurrentAttack => Attacks[Combat.Attack.attackIndex].attack;

    void OnDied()
    {
        ChangeState(Dead);
    }

    // stop fighting a corpse, also cancels a swing in progress
    void OnTargetDied()
    {
        if (machine.Current == Dead || machine.Current == Idle || machine.Current == Return) return;
        if (Boss != null)
        {
            // stands where it is, the respawn resets it
            Debug.Log($"[Enemy] {name} target died, standing down");
            ChangeState(Idle);
            return;
        }
        Debug.Log($"[Enemy] {name} target died, returning");
        ChangeState(Return);
    }

    // animation events, only the active attack acts on them
    public void AttackHit()
    {
        if (InAttack) Combat.Attack.OnHit();
    }

    public void AttackEnd()
    {
        if (InAttack) Combat.Attack.OnEnd();
    }

    // player-only cancel point on the shared slash clip, enemies finish at AttackEnd
    public void AttackRecover() { }

    // the roar reuses the player's PowerUp clip and its heal events
    public void HealApply() { }

    public void HealEnd()
    {
        if (InPhaseTransition) PhaseTransition.OnEnd();
    }

    public bool InAttack => machine.Current == Combat && Combat.Sub.Current == Combat.Attack;
    bool InPhaseTransition => Boss != null && machine.Current == PhaseTransition;

    public void ReportAttackEnded() => attackEndedAt = Time.time;

    // enemies take turns: nobody starts while another is swinging, or just after. Retaliation ignores this
    public bool IsMyTurn()
    {
        foreach (EnemyBrain other in active)
            if (other != this && (other.InAttack || Time.time < other.attackEndedAt + config.groupAttackGap)) return false;
        return true;
    }

    // weighted random pick from attacks that are off cooldown and in reach; -1 if none
    public int PickAttack()
    {
        if (!Stamina.CanAct) return -1;

        float total = 0f;
        for (int i = 0; i < Attacks.Count; i++)
            if (CanUse(i)) total += Attacks[i].weight;
        if (total <= 0f) return -1;

        float roll = Random.value * total;
        for (int i = 0; i < Attacks.Count; i++)
        {
            if (!CanUse(i)) continue;
            roll -= Attacks[i].weight;
            if (roll <= 0f) return i;
        }
        return -1;
    }

    bool CanUse(int i)
    {
        return Time.time >= attackReadyAt[i] && DistanceToTarget <= Attacks[i].attack.range - config.reachBuffer;
    }

    public void StartCooldown(int i)
    {
        attackReadyAt[i] = Time.time + Attacks[i].cooldown;
    }

    public Vector3 ToTarget => (target.transform.position - transform.position).Flat();

    public float DistanceToTarget => ToTarget.magnitude;

    public float DistanceFromSpawn => (transform.position - SpawnPoint).Flat().magnitude;

    public float CombatRange
    {
        get
        {
            float range = 0f;
            foreach (EnemyAttack a in Attacks) range = Mathf.Max(range, a.attack.range);
            return range + config.combatRangeMargin;
        }
    }

    // sight, or hearing inside the player's noise radius
    public bool NoticesTarget()
    {
        if (target.IsDead || Boss != null) return false;
        if (CanSeeTarget()) return true;
        if (DistanceToTarget > targetNoise.Radius) return false;
        Debug.Log($"[Enemy] {name} heard the player ({DistanceToTarget:F1} m)");
        return true;
    }

    public bool CanSeeTarget()
    {
        if (DistanceToTarget > config.detectionRange) return false;
        if (Vector3.Angle(transform.forward, ToTarget) > config.viewAngle) return false;

        Vector3 eye = transform.position + Vector3.up * config.eyeHeight;
        Vector3 aim = target.transform.position + Vector3.up * config.targetHeight;
        if (!Physics.Linecast(eye, aim, out RaycastHit hit, config.lineOfSightMask, QueryTriggerInteraction.Ignore))
            return true;
        return hit.transform.IsChildOf(target.transform);
    }

    public bool ShouldGiveUp => Boss == null && (
        DistanceToTarget > config.loseTrackRange ||
        (Time.time >= leashIgnoredUntil && DistanceFromSpawn > config.leashDistance));
}
