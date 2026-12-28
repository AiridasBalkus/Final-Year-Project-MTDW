using UnityEngine;

// Punish window: stands still without turning.
public class EnemyRecoverState : EnemyState
{
    float doneAt;

    public EnemyRecoverState(EnemyBrain brain) : base("Recover", brain) { }

    public override void Enter()
    {
        // scales with the swing's speed like the rest of the attack
        doneAt = Time.time + brain.config.recoverTime * brain.RecoverMult / brain.Combat.Attack.Speed;
    }

    public override void Tick()
    {
        brain.Motor.Stop();
        if (Time.time >= doneAt)
            brain.Combat.Sub.Change(brain.Combat.Reposition);
    }
}
