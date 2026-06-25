public class ScropModePick : BT_Node
{
    private Scropion scop;

    public ScropModePick(Scropion scop)
    {
        this.scop = scop;
    }

    public override State Tick()
    {
        scop.Attack_mode();
        return State.Success;   
    }

}
