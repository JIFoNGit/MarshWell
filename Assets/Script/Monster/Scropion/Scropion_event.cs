using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scropion_event : MonoBehaviour
{
    [SerializeField]private Scropion boss;
    private void Start()
    {
        boss= GetComponentInParent<Scropion>();
    }

    public void Attack_Tail()
    {
        //Debug.Log("ATK_enent");
        boss.Tail_attack();
    }

    public void Attack_Hand()
    {
        //Debug.Log("ATK_enent");
        boss.Hand_attack();
    }

    public void Attack_Jump()
    {
        boss.Jump();
    }

    public void Attack_Down()
    {
        boss.Down_Attack();
        //Debug.Log("Ani_Down");
    }


    public void Atk_end()
    {
        boss.Attack_last_time_1=Time.time;
        boss.IsAttacking=false;
    }


}
