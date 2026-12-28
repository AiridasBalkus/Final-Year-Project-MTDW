using System.Collections.Generic;
using UnityEngine;

// Three Enemy A against the player in Area01's hall.
// 1. they take turns: never two swinging at once, a gap between attacks, and all of them get a turn
// 2. the player's swing is quick enough to land between those attacks, and a buffered second one chains straight on
// Play mode only: the other enemies are switched off, the player is refilled every frame and has high poise.
public class GroupFightTest : PlayModeTest
{
    public override string Name => "GroupFight";

    const float FightTime = 24f;

    readonly List<EnemyBrain> group = new List<EnemyBrain>();
    readonly Dictionary<EnemyBrain, int> turns = new Dictionary<EnemyBrain, int>();
    int phase = 1;
    float phaseStart, pressedAt = -1f, hitAt = -1f, secondHitAt = -1f;
    bool pressedAgain;
    EnemyBrain swinging;
    float lastEnd = -10f, shortestGap = 100f;
    int mostAtOnce;

    protected override void Setup()
    {
        foreach (EnemyBrain e in Object.FindObjectsByType<EnemyBrain>())
        {
            if (e.name.StartsWith("EnemyA_Hall")) { group.Add(e); turns[e] = 0; }
            else e.gameObject.SetActive(false);
        }
        PlayerStats.poiseBase = 1000f;
        Teleport(new Vector3(0f, 0f, 54f), Vector3.forward);
        foreach (EnemyBrain e in group) e.Engage();
        phaseStart = Time.time;
        Log($"--- {group.Count} enemies attack a player who stands still for {FightTime} s");
    }

    protected override void OnLog(string line)
    {
        if (line.StartsWith("[Hit] Player") && pressedAt > 0f)
        {
            if (hitAt < 0f) hitAt = Time.time;
            else if (secondHitAt < 0f) secondHitAt = Time.time;
        }
        if (line.StartsWith("[Enemy]")) Log(line);
    }

    protected override bool Step(float now)
    {
        PlayerStats.RestoreAll();
        if (phase == 1)
        {
            int count = 0;
            EnemyBrain current = null;
            foreach (EnemyBrain e in group)
                if (e.InAttack) { count++; current = e; }
            mostAtOnce = Mathf.Max(mostAtOnce, count);

            if (current != swinging)
            {
                if (swinging != null) lastEnd = now;
                if (current != null)
                {
                    turns[current]++;
                    shortestGap = Mathf.Min(shortestGap, now - lastEnd);
                }
                swinging = current;
            }
            if (now - phaseStart < FightTime) return false;

            float gap = group[0].config.groupAttackGap;
            Check($"never two swinging at once (most {mostAtOnce})", mostAtOnce == 1);
            Check($"at least {gap} s between attacks ({shortestGap:F2} s)", shortestGap >= gap - 0.05f);
            string list = "";
            bool all = true;
            foreach (EnemyBrain e in group) { list += $"{e.name} {turns[e]}  "; all &= turns[e] >= 1; }
            Check($"everyone gets turns ({list.Trim()})", all);

            for (int i = 1; i < group.Count; i++) group[i].gameObject.SetActive(false);
            Transform target = group[0].transform;
            Teleport(target.position + target.forward * 1.5f, -target.forward);
            LockOnto(target.GetComponent<LockOnTarget>()); // so the swing is timed even if it steps out of reach
            phase = 2;
            phaseStart = now;
            return false;
        }

        if (pressedAt < 0f)
        {
            if (now - phaseStart < 0.3f) return false;
            pressedAt = now;
            PressAttack();
            return false;
        }
        if (!pressedAgain && now - pressedAt > 0.5f)
        {
            pressedAgain = true; // still swinging, so this one is buffered
            PressAttack();
        }
        if ((secondHitAt < 0f || Fsm.State == CombatState.Attacking) && now - pressedAt < 3f) return false;
        Check($"the player's swing lands within 0.55 s of the press ({hitAt - pressedAt:F2} s)", hitAt > 0f && hitAt - pressedAt <= 0.55f);
        Check($"a buffered second swing lands within 0.8 s of the first ({secondHitAt - hitAt:F2} s)", secondHitAt > 0f && secondHitAt - hitAt <= 0.8f);
        Check($"both swings are over within 1.6 s ({now - pressedAt:F2} s)", now - pressedAt <= 1.6f);
        return true;
    }
}
