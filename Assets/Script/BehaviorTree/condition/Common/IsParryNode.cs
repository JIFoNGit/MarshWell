
public class IsParryNode : BT_Node
{
    private Enemy_Base enemy;

    public IsParryNode(Enemy_Base Enemy)
    {
        this.enemy = Enemy;
    }
    public override State Tick()
    {
        if (enemy.isParryDuration())
        {
            return State.Success;
        }
        return State.Failure;
    }
}
