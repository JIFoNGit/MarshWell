using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Little_Bug : Enemy_Base
{
    public Transform Enemy_Atk_Poi;
    private float Enemy_Atk_radius;
    private Animator Enemy_Animator;


    //Littlebug_info

    protected override void Awake()
    {
        base.Awake();
        Enemy_Animator = GetComponentInChildren<Animator>();


        attack_distance = 0.8f;
        Enemy_Atk_Poi = transform.Find("Little_Bug_ATK_Poi");
        Enemy_Atk_radius = .25f;
        detectRange = 4f;
        Parryed_Duration = 1.5f;

        Attack_last_time_1_CD =1f;
    }

    protected override void Start()
    {
        base.Start();
        set_Speed(1f);
        setATK_Power(1f);
        QTE_Ctr.HideQTE();

        root = new Selector(new List<BT_Node>
        {
            new Sequence(new List<BT_Node>
            {
                new IsParryNode(this),
                new ParryActNode(this)
            }),

            new Sequence(new List<BT_Node>
            {
                new IsCombatNode(this),

                new Selector(new List<BT_Node>
                {
                    new Sequence(new List<BT_Node>
                    {
                        new inAtkRangeNode(this),
                        new CanAttack(this),
                        new AttackNode(this)
                        
                    }),

                    new ChaseNode(this),

                })
            }),
            new PatrolNode(this)
        });
    }

    void Update()
    {
        if (isParryDuration()) { return; }
        //Patrol(Start_poi.position, final_poi.position);
        UpdateCombatState();
        //DecideAction();
        root.Tick();

        Enemy_Animator.SetBool("isMoving", Enemy_rigi.velocity.x != 0);
    }

    //Atk Area

    //private float Preparing_ATK = 0.6f;
    //protected override IEnumerator Attack()
    //{
    //    CurrentQTE = (QTE_Type)Random.Range(0, 2);

    //    QTE_Ctr.ShowQTE(CurrentQTE);

    //    Enemy_Animator.SetTrigger("Enemy_Attack");


    //    IsPreparingAttack = true;
    //    yield return new WaitForSeconds(Preparing_ATK);
    //    IsPreparingAttack = false;
    //    QTE_Ctr.HideQTE();

    //    Collider2D hit = Physics2D.OverlapCircle(Enemy_Atk_Poi.position, Enemy_Atk_radius, PlayerMask);

    //    if (hit != null && hit.TryGetComponent<IDamageable>(out var DmgObj))
    //    {
    //        DmgObj.TakeDamage(getATK_Power(), transform, Knock_Back_Force);
    //        //Debug.Log("ATK");
    //    }
    //}

    public override void AttackNew()
    {
        base.AttackNew();
        Enemy_Animator.SetTrigger("Enemy_Attack");

    }

    public void AttackHit()
    {
        Dash(0.2f * Mathf.Sign(transform.localScale.x), 0);
        IsPreparingAttack = false;
        QTE_Ctr.HideQTE();
        
        Collider2D hit = Physics2D.OverlapCircle(Enemy_Atk_Poi.position, Enemy_Atk_radius, PlayerMask);

        if (hit != null && hit.TryGetComponent<IDamageable>(out var DmgObj))
        {
            DmgObj.TakeDamage(getATK_Power(), transform, Knock_Back_Force);
        }
    }

    public void AttackEnd()
    {
        IsAttacking = false;
        Attack_last_time_1 = Time.time;
    }


    //Show range
    private void OnDrawGizmosSelected()
    {
        if (Enemy_Atk_Poi == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Enemy_Atk_Poi.position, Enemy_Atk_radius);
        
    }

    
}


