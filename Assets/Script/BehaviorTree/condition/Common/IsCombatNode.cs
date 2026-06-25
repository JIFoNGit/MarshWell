
public class IsCombatNode : BT_Node
{
    private Enemy_Base enemy;

    public IsCombatNode(Enemy_Base Enemy)
    {
        this.enemy = Enemy;
    }
    public override State Tick()
    {
        if (enemy.InCombat())
        {
            return State.Success;
        }
        return State.Failure;
    }
}
