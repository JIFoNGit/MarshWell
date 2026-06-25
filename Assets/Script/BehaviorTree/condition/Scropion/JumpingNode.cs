
public class JumpingNode : BT_Node
{
    private Scropion scop;
    private bool hasLeave=false;

    public JumpingNode(Scropion scop)
    {
        this.scop=scop;
    }

    public override State Tick()
    {
        
        if (scop.CanDownAtk && !scop.isGround())
        {
            scop.Down_Hit();
            hasLeave = true;
            return State.Running;
        }

        if (!hasLeave)
        {
            return State.Running;
        }

        
        scop.IsAttacking = false;
        hasLeave = false;
        return State.Success;

    }

}
