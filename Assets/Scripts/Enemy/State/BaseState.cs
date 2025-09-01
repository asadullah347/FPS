public abstract class BaseState
{   //Instance of enemy class , Instance of statemachine class
    public Enemy enemy;
    public StateMaaachine stateMachine;
    public abstract void Enter();
    public abstract void Perform();
    public abstract void Exit();
}
