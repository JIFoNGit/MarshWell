public class HorSprintNode : BT_Node
{
    private Horn enemy;

    public HorSprintNode(Horn hor)
    {
        this.enemy= hor;
    }

    public override State Tick()
    {
        

        if (enemy.isParryed)
        {
            enemy.isParryed = false;
            enemy.End_SPrint();
            return State.Failure;
        }


        enemy.Horn_Sprint();
        return State.Success;
    }

}