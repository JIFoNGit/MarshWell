
using UnityEngine;

public class PrepareNode : BT_Node
{
    private Enemy_Base enemy;
    public PrepareNode(Enemy_Base ene) 
    {
        this.enemy = ene;
    }

    public override State Tick()
    {
        enemy.PrepareATK();
        enemy.SetATKlast_1(Time.time);
        return State.Success;
    }
}

//Using program-controlled timing
