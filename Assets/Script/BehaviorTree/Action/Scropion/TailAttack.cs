
public class TailAttack : BT_Node
{
    private Scropion scop;

    public TailAttack(Scropion scop)
    {
        this.scop = scop;
    }

    public override State Tick()
    {
        if (scop.CurrentAttack != Boss_Base.AttackType.TypeB)
        {
            return State.Failure;
        }

        scop.Call_Tail();
        return State.Success;
    }


}
