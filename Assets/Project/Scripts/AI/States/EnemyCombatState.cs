// Composite: Reposition -> Attack -> Recover -> Reposition.
public class EnemyCombatState : EnemyState
{
    public EnemyRepositionState Reposition { get; }
    public EnemyAttackState Attack { get; }
    public EnemyRecoverState Recover { get; }

    public EnemyCombatState(EnemyBrain brain) : base("Combat", brain)
    {
        Sub = new StateMachine();
        Reposition = new EnemyRepositionState(brain);
        Attack = new EnemyAttackState(brain);
        Recover = new EnemyRecoverState(brain);
    }

    public override void Enter()
    {
        Sub.Change(Reposition);
    }

    // no reach or cooldown check: Reposition picks an attack that passes them, retaliation skips them
    public void StartAttack(int index)
    {
        Attack.attackIndex = index;
        Sub.Change(Attack);
    }

    public override void Tick()
    {
        // only leave between attacks, never mid-swing or during the punish window
        if (Sub.Current != Reposition) return;

        if (brain.ShouldGiveUp)
            brain.ChangeState(brain.Return);
        else if (brain.DistanceToTarget > brain.CombatRange + brain.config.combatRangeMargin)
            brain.ChangeState(brain.Chase);
    }
}
