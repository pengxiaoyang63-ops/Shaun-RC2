public interface IState
{
    void Enter();
    void Tick(float deltaTime);
    void FixedTick(float deltaTime);
    void Exit();
}

public abstract class State : IState
{
    public virtual void Enter() { }
    public virtual void Tick(float deltaTime) { }
    public virtual void FixedTick(float deltaTime) { }
    public virtual void Exit() { }
}

public class StateMachine
{
    public IState Current { get; private set; }

    public void Initialize(IState start)
    {
        if (start == null) return;
        Current = start;
        Current.Enter();
    }

    public void ChangeState(IState next)
    {
        if (next == null || ReferenceEquals(next, Current)) return;
        Current?.Exit();
        Current = next;
        Current.Enter();
    }

    public void Tick(float deltaTime) => Current?.Tick(deltaTime);
    public void FixedTick(float deltaTime) => Current?.FixedTick(deltaTime);
}
