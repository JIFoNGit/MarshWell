public class inAtkRangeNode : BT_Node
{
    private Enemy_Base enemy;

    public inAtkRangeNode (Enemy_Base ene)
    {
        this.enemy = ene;
    }
    public override State Tick()
    {
        if (enemy.inAttackRange()) return State.Success;
        return State.Failure;
    }
}
