// Base for every enemy state, gives it the brain.
public abstract class EnemyState : State
{
    protected readonly EnemyBrain brain;

    protected EnemyState(string name, EnemyBrain brain) : base(name)
    {
        this.brain = brain;
    }
}
