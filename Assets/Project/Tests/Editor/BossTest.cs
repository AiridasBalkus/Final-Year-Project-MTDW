using UnityEngine;
using UnityEngine.AI;

// Boss fight: start, no leash, phase change, reset on player death, victory (parts listed in the README).
public class BossTest : PlayModeTest
{
    public override string Name => "Boss";
    protected override float TimeLimit => 120f;

    static readonly int AttackSpeedHash = Animator.StringToHash("AttackSpeed");

    BossFight fight;
    EnemyBrain boss;
    CombatStats bossStats;
    BossDoor door;
    NavMeshObstacle doorObstacle;
    BossHealthBar bar;
    VictoryScreen victory;
    DeathScreen deathScreen;

    int phase;
    float phaseStart;
    bool acted;
    bool staggered;
    float walkPhase1;
    float farthestFromSpawn;
    float transitionStart;
    float bossDiedAt;

    float Clock => Time.realtimeSinceStartup; // Time.time stops once VICTORY pauses the game

    protected override void Setup()
    {
        fight = Object.FindAnyObjectByType<BossFight>();
        boss = fight.boss;
        bossStats = boss.GetComponent<CombatStats>();
        door = fight.door;
        doorObstacle = door.GetComponent<NavMeshObstacle>();
        bar = fight.healthBar;
        victory = fight.victory;
        deathScreen = Object.FindAnyObjectByType<DeathScreen>();
        foreach (EnemyBrain e in Object.FindObjectsByType<EnemyBrain>())
            if (e != boss) e.gameObject.SetActive(false);

        // a regular enemy with these would give up straight away
        boss.config = Object.Instantiate(boss.config);
        boss.config.leashDistance = 1f;
        boss.config.loseTrackRange = 1f;

        // the boss's hits can't kill or stagger the player
        PlayerStats.healthBase = 100000f;
        PlayerStats.poiseBase = 1000f;
        PlayerStats.RestoreAll();

        walkPhase1 = boss.WalkSpeed;
        door.Open();
        Teleport(new Vector3(0f, 0f, 69f), Vector3.forward);
        Next(1, "1. entering the arena starts the fight");
    }

    void Next(int next, string description)
    {
        phase = next;
        phaseStart = Clock;
        acted = false;
        Log("--- " + description);
    }

    protected override void OnLog(string line)
    {
        if (line.Contains($"{boss.name} staggered")) staggered = true;
    }

    protected override bool Step(float now)
    {
        float t = Clock - phaseStart;
        if (t > 20f)
        {
            Check($"part {phase} finishes in time", false);
            return true;
        }

        switch (phase)
        {
            case 1:
                if (t < 2f) break; // the door finishes opening
                if (!acted)
                {
                    acted = true;
                    Check($"no fight before the arena (active {fight.Active}, bar {bar.Visible}, boss {boss.StatePath})", !fight.Active && !bar.Visible && boss.StatePath == "Idle");
                    Teleport(new Vector3(0f, 0f, 75f), Vector3.forward);
                    break;
                }
                if (t < 2.3f) break;
                Check($"fight active ({fight.Active}), boss engaged ({boss.StatePath})", fight.Active && boss.StatePath != "Idle");
                Check($"door shutting ({door.IsOpen}) and blocking the NavMesh ({doorObstacle.enabled})", !door.IsOpen && doorObstacle.enabled);
                Check($"boss bar shown with the name \"{bar.nameLabel.text}\"", bar.Visible && bar.nameLabel.text == "The Hollow Warden");
                Next(11, "1b. the door is shut");
                break;

            case 11:
                if (t < 1.8f) break;
                Check($"door back down ({door.transform.position.y:F2} m)", Mathf.Abs(door.transform.position.y - 2f) < 0.05f);
                Check("the door can't be opened during the fight", !door.CanInteract);
                // far corner, so it chases well past its leash
                Teleport(new Vector3(-10.5f, 0f, 94f), Vector3.forward);
                Next(2, "2. no leash");
                break;

            case 2:
                farthestFromSpawn = Mathf.Max(farthestFromSpawn, boss.DistanceFromSpawn);
                if (boss.StatePath == "Return" || boss.StatePath == "Idle")
                {
                    Check($"boss never gives up ({boss.StatePath} at {boss.DistanceFromSpawn:F1} m from spawn)", false);
                    return true;
                }
                if (t < 6f) break;
                Check($"kept fighting {farthestFromSpawn:F1} m from spawn with a {boss.config.leashDistance} m leash ({boss.StatePath})",
                    farthestFromSpawn > 5f && !boss.ShouldGiveUp);
                Check($"phase 1 pool and speeds (phase {boss.Phase}, attack x{boss.AttackSpeedMult}, recover x{boss.RecoverMult})",
                    boss.Phase == 1 && boss.Attacks == boss.config.attacks && boss.AttackSpeedMult == 1f && boss.RecoverMult == 1f);
                Next(3, "3. phase change at 50%");
                break;

            case 3:
                if (!acted)
                {
                    acted = true;
                    bossStats.TakeDamage(bossStats.Health - bossStats.MaxHealth / 2 - 10);
                    Check($"still phase 1 just above half ({bossStats.Health}/{bossStats.MaxHealth}, {boss.StatePath})", boss.Phase == 1 && boss.StatePath != "PhaseTransition");
                    bossStats.TakeDamage(20);
                    Check($"crossing half starts the roar ({bossStats.Health}/{bossStats.MaxHealth}, {boss.StatePath})", boss.StatePath == "PhaseTransition");
                    transitionStart = Clock;
                    staggered = false;
                    break;
                }
                if (t < 0.5f) break;
                int before = bossStats.Health;
                bossStats.TakePoiseDamage(10000f);
                bossStats.TakeDamage(10);
                Check($"a poise break doesn't stagger the roar ({boss.StatePath}, staggered {staggered})", boss.StatePath == "PhaseTransition" && !staggered);
                Check($"damage still lands during the roar ({before} -> {bossStats.Health})", bossStats.Health == before - 10);
                Next(31, "3b. the roar ends in phase 2");
                break;

            case 31:
                if (boss.StatePath == "PhaseTransition") break;
                float roar = Clock - transitionStart;
                Check($"roar plays out ({roar:F2} s), then fights on ({boss.StatePath})", roar > 1.5f && boss.StatePath.StartsWith("Combat"));
                Check($"phase 2 pool ({boss.Attacks.Count} attacks)", boss.Phase == 2 && boss.Attacks == boss.Boss.phase2Attacks);
                Check($"moves faster ({walkPhase1:F2} -> {boss.WalkSpeed:F2} m/s, x{boss.Boss.phase2MoveSpeedMult})",
                    Mathf.Abs(boss.WalkSpeed - walkPhase1 * boss.Boss.phase2MoveSpeedMult) < 0.001f);
                Check($"recovers faster (x{boss.RecoverMult})", Mathf.Approximately(boss.RecoverMult, boss.Boss.phase2RecoverMult));
                boss.Combat.StartAttack(3);
                Next(32, "3c. phase 2 swings faster");
                break;

            case 32:
                if (t < 0.1f) break;
                AttackData leap = boss.Attacks[3].attack;
                float speed = boss.Animator.GetFloat(AttackSpeedHash);
                float min = leap.speedMin * boss.Boss.phase2AttackSpeedMult - 0.001f;
                float max = leap.speedMax * boss.Boss.phase2AttackSpeedMult + 0.001f;
                Check($"the leap ({boss.StatePath}) plays at x{speed:F2}, inside {min:F2}-{max:F2}",
                    boss.StatePath == "Combat/Attack" && speed >= min && speed <= max);
                Next(4, "4. player death resets the fight");
                break;

            case 4:
                if (!acted) { acted = true; PlayerStats.TakeDamage(1000000); break; }
                if (deathScreen.Visible || Fsm.State == CombatState.Dead) break;
                if (t < 0.3f) break;
                float off = FlatDistance(boss.transform.position, boss.SpawnPoint);
                Check($"boss reset: {bossStats.Health}/{bossStats.MaxHealth}, phase {boss.Phase}, {off:F2} m from spawn, {boss.StatePath}",
                    bossStats.Health == bossStats.MaxHealth && boss.Phase == 1 && off < 0.2f && boss.StatePath == "Idle");
                Check($"phase 1 speed back ({boss.WalkSpeed:F2} m/s)", Mathf.Abs(boss.WalkSpeed - walkPhase1) < 0.001f);
                Check($"door reopened ({door.IsOpen}, obstacle {doorObstacle.enabled}), bar hidden ({bar.Visible}), fight off ({fight.Active})",
                    door.IsOpen && !doorObstacle.enabled && !bar.Visible && !fight.Active && !fight.Won);
                Next(5, "5. the boss's death");
                break;

            case 5:
                if (t < 2f) break;
                if (!acted)
                {
                    acted = true;
                    Check($"the boss waits while the player is away ({boss.StatePath})", boss.StatePath == "Idle");
                    Teleport(new Vector3(0f, 0f, 75f), Vector3.forward);
                    break;
                }
                if (t < 2.3f) break;
                if (bossDiedAt <= 0f)
                {
                    Check($"re-entering starts the fight again (active {fight.Active}, door open {door.IsOpen}, bar {bar.Visible})", fight.Active && !door.IsOpen && bar.Visible);
                    bossStats.TakeDamage(1000000);
                    bossDiedAt = Clock;
                    Check($"boss dead ({boss.StatePath}), fight won ({fight.Won})", boss.StatePath == "Dead" && fight.Won);
                    Check($"door opens ({door.IsOpen}), bar hidden ({bar.Visible})", door.IsOpen && !bar.Visible);
                    break;
                }
                float since = Clock - bossDiedAt;
                if (since < 1.5f)
                {
                    if (victory.Visible) { Check($"VICTORY waits for the fall (shown after {since:F2} s)", false); return true; }
                    break;
                }
                if (!victory.Visible && since < 4f) break;
                Check($"VICTORY shown {since:F2} s after the boss died", victory.Visible && victory.panel.activeSelf && since < 2.6f);
                Check($"gameplay paused (timeScale {Time.timeScale})", Time.timeScale == 0f);
                return true;
        }
        return false;
    }
}
