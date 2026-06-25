public class JumpAttack : BT_Node
{
    private Scropion scop;
    

    public JumpAttack (Scropion scop)
    {
        this.scop = scop;
    }

    public override State Tick()
    {   
        if (scop.CurrentAttack != Boss_Base.AttackType.TypeC)
        {
            return State.Failure;
        }

        scop.Call_Jump();
        return State.Success;

    }
}