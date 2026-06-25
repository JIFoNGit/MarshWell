
public class HandAttack : BT_Node
{
    private Scropion scop; 

    public HandAttack(Scropion scop)
    {
        this.scop = scop;
    }

    public override State Tick()
    {
        if (scop.CurrentAttack != Boss_Base.AttackType.TypeA)
        {
            return State.Failure;
        }

        scop.Call_Hand();
        return State.Success;
    }



}
