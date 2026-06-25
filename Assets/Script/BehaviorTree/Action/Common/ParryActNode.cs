using UnityEngine;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class ParryActNode : BT_Node
{
    private Enemy_Base enemy;

    public ParryActNode(Enemy_Base ene)
    {
        this.enemy = ene;
    }

    public override State Tick()
    {

        //enemy.StopMove();   
        enemy.getMosRigi().velocity = Vector2.zero;

        return State.Success;
    }
}
