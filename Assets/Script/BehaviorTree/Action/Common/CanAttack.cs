
using UnityEngine;

public class CanAttack : BT_Node
{

    private Enemy_Base enemy;
    

    public CanAttack(Enemy_Base ene)
    {
        enemy = ene;
        
    }

    public override State Tick()
    {
        
        if (enemy.CanAttack(enemy.GetATKLastTime_1(),enemy.GetATKCD_1()))
        {
            
            return State.Success;
        }
        return State.Failure;

    }
}
