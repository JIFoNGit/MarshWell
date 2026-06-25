

public class ScropEndATK : BT_Node
{
    private Scropion scop;
    public ScropEndATK(Scropion scop)
    {
        this.scop = scop;
    }

    public override State Tick()
    {
        if (scop.IsAttacking) return State.Running;

        return State.Success;
    }




}
