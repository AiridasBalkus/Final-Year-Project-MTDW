using UnityEngine;

// Final state. Disabling LockOnTarget makes the player's lock-on drop it.
public class EnemyDeadState : EnemyState
{
    static readonly int DieHash = Animator.StringToHash("Die");


    public EnemyDeadState(EnemyBrain brain) : base("Dead", brain) { }

    public override void Enter()
    {
        brain.Motor.Stop();
        brain.Motor.BeginAction(1f); // the death clip's forward fall moves the body
        brain.Animator.SetTrigger(DieHash);
        brain.GetComponent<LockOnTarget>().enabled = false;
        brain.GetComponent<Collider>().enabled = false;
        Debug.Log($"[Enemy] {brain.name} dead");
    }
}
