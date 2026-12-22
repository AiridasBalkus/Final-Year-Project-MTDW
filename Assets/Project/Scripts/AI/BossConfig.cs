using System.Collections.Generic;
using UnityEngine;

// An EnemyBrain with this config is a boss: waits to be engaged, never leashes, has a phase 2.
[CreateAssetMenu(menuName = "MTDW/Boss Config")]
public class BossConfig : EnemyConfig
{
    [Header("Phase 2")]
    [Range(0f, 1f)] public float phaseThreshold = 0.5f; // of max health
    public List<EnemyAttack> phase2Attacks = new List<EnemyAttack>(); // keep phase 1's attacks at the same indexes
    public float phase2AttackSpeedMult = 1.15f;
    public float phase2RecoverMult = 0.7f;
    public float phase2MoveSpeedMult = 1.2f;
}
