
public class ChaseNode : BT_Node
{
    private Enemy_Base enemy;

    public ChaseNode(Enemy_Base ene)
    {
        this.enemy = ene;
    }

    public override State Tick()
    {
        enemy.chase();
        
        return State.Success;
    }
}
