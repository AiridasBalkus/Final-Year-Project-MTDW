using UnityEngine;

// Boss roar into phase 2, unstaggerable; ends on the PowerUp clip's HealEnd event.
public class BossPhaseTransitionState : State
{
    static readonly int RoarHash = Animator.StringToHash("Roar");

    readonly EnemyBrain brain;

    public BossPhaseTransitionState(EnemyBrain brain) : base("PhaseTransition")
    {
        this.brain = brain;
    }

    public override void Enter()
    {
        brain.Motor.Stop();
        brain.Cue.Off();
        brain.Animator.SetTrigger(RoarHash);
        Debug.Log($"[Enemy] {brain.name} phase transition");
    }

    public override void Tick()
    {
        brain.Motor.Stop();
    }

    public void OnEnd()
    {
        brain.EnterPhase2();
        brain.ChangeState(brain.Combat);
    }

    public override void Exit()
    {
        brain.Animator.ResetTrigger(RoarHash);
    }
}
