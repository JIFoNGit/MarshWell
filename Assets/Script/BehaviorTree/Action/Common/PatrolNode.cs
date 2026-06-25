using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolNode : BT_Node
{
    private Enemy_Base enemy;

    public PatrolNode(Enemy_Base ene)
    {
        this.enemy = ene;
    }

    public override State Tick()
    {
        enemy.PatrolNew(enemy.Start_poi.position, enemy.final_poi.position);
        return State.Success;
    }
}
