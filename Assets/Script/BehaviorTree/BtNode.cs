public abstract class BT_Node
{
    public enum State { Success, Failure, Running }

    public abstract State Tick();

}