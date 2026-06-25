using Mono.Cecil.Cil;
using UnityEngine;

public class IsSprinting : BT_Node
{
    private Horn enemy;

    public IsSprinting(Horn horn)
    {
        this.enemy = horn;
    }
    public override State Tick()
    {
        if (!enemy.is_Sprint()) return State.Failure;

        if (enemy.isParryDuration())
        {
            enemy.End_SPrint();
            return State.Failure;
        }

        enemy.MoveForward();
        enemy.HornHit();

        

        if (enemy.PlayerHIt || enemy.WallHIt || !enemy.Player_in_Range(7))
        {
            enemy.Hitting_Ti = 0f;
            if (enemy.PlayerHIt && !enemy.Horn_Attacked)
            {
                if (enemy.hit.TryGetComponent<IDamageable>(out var obj))
                {
                    obj.TakeDamage(enemy.getATK_Power(), enemy.transform, enemy.getKnock_Back_Force());
                    enemy.Hitting_Ti = 2f;
                }
                enemy.Horn_Attacked = true;
            }

        return State.Success;
        }


        return State.Running;
    }
}
