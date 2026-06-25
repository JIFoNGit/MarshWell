using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Base : Enemy_Base
{
    
    [SerializeField] protected Animator Enemy_Animator;


    public Transform Bottom;
    [SerializeField] protected Vector2 Bottom_Size = new Vector2(5f, .5f);
    [SerializeField] protected LayerMask GroundLayer;


    public enum AttackType
    {
        TypeA, TypeB,TypeC
    }

    public AttackType CurrentAttack;

    public void MoveToTarget(Transform Target, float Stop_distacne)
    {
        if ((Vector2.Distance(transform.position, Target.position) > Stop_distacne) && isGround())
        {
            turn_Direction(Target);
            Enemy_rigi.velocity = new(get_Speed() * getDirection().x, Enemy_rigi.velocity.y);
            //Enemy_Animator.SetBool("Walk", isGround());
        }
        //else
        //{
        //    Enemy_Animator.SetBool("Walk", false);
        //}
    }

    

    public bool isGround()
    {

        bool isGround = Physics2D.OverlapBox(Bottom.position, Bottom_Size, 0, GroundLayer);
        return isGround;
    }

    
}
