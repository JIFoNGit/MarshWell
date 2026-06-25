public class HorEndSprtNode : BT_Node
{
    private Horn enemy;

    public HorEndSprtNode(Horn hor)
    {
        this.enemy = hor;
    }

    public override State Tick()
    {
        enemy.End_SPrint();
        return State.Success;
    }

}