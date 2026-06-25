using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using UnityEngine;

public class Scropion : Boss_Base
{
      
    //Attack animation
    Action[] ATK_tpye;
    

    public Transform Tail;
    public Transform Hand;
    public Transform Respawn_poi;
    public Transform Attack_poi;
    [SerializeField] private float Tail_radius=1.5f;
    [SerializeField] private float Hand_radius=1.5f;


    float jumpForce=10f;



    private float MaxSpeed=9;

    public bool CanDownAtk=false;


    private int last_type=0;

    
    

    protected override void Start()
    {
        base.Start();
        ATK_tpye = new Action[] { Call_Hand, Call_Tail, Call_Jump };
        
        setDetectRange(15f);
        attack_distance = 7f;

        Attack_last_time_1_CD = 2;
        HP = 100;
        Enemy_Animator = GetComponentInChildren<Animator>();
        setATK_Power(15f);
        set_Speed(3f);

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
                        //AttackModePick
                        new ScropModePick(this),
                        //prepare
                        new PrepareNode(this),
                        //AttackAct   
                        new Selector(new List<BT_Node>
                        {
                            new HandAttack(this),
                            new TailAttack(this),
                            new Sequence(new List<BT_Node>
                            {
                                new JumpAttack(this),
                                new JumpingNode(this),

                            })
                          
                            
                        }),
                        //endNode
                        new ScropEndATK(this) 

                    }),

                    new ChaseNode(this)
                })

            }),

            //BackToHome & reset
            
        });
               
    }
    

    private void Update()
    {
        //Boss_Battle();
                
        UpdateCombatState();
        UpdateAI();
        UpdateAnimatorParams();

    }
    
    private void UpdateAnimatorParams()
    {
        Enemy_Animator.SetBool("isGround", isGround());
        Enemy_Animator.SetFloat("G", Enemy_rigi.velocity.y);
        Enemy_Animator.SetBool("Walk", isMoving);
        
        
    }

    private void UpdateAI()
    {
        root.Tick();
    }

    private bool isMoving;
    protected override void UpdateCombatState()
    {
        base.UpdateCombatState();
        isMoving = !IsAttacking && isGround() && Enemy_rigi.velocity.x != 0;

    }




    //public override void TryAttack(ref float last_time, float last_time_CD)
    //{
    //    if (last_time_CD < Time.time - last_time && isGround())
    //    {
    //        last_time = Time.time;
    //        Attack_mode();
    //        return;
    //    }
    //    MoveToTarget(Pyr.transform, 5);


    //}


    public void Attack_mode()
    {
        int R_num = UnityEngine.Random.Range(0, ATK_tpye.Length);
        int jumpIndex = Array.IndexOf(ATK_tpye, Call_Jump);

        
        if (last_type == jumpIndex && R_num == last_type)
        {
            R_num = UnityEngine.Random.Range(0, ATK_tpye.Length - 1);
        }
        last_type = R_num;

        CurrentAttack = (AttackType)R_num;

        //ATK_tpye[R_num].Invoke();

    }
    
    //protected void Boss_Battle()
    //{

    //    if (Sight_Line()) IsBattling = true;

    //    if (!IsBattling)
    //    {

    //        MoveToTarget(Respawn_poi, touch_distance); //1 Node
    //        return;
    //    }
    //    //Down_Hit(); // 2Node

    //    turn_ftion(Pyr.transform);

    //    if (isParryDuration()) { return; }
    //    TryAttack(ref Attack_last_time_1, Attack_last_time_1_CD);


    //    if (!Player_in_Range(15)) IsBattling = false;


    //}




    public void Call_Hand()
    {
        //Debug.Log("Hand_ATK");
        QTE_Ctr.MoveTo(Hand.position);
        Random_QTE();
        Enemy_Animator.SetTrigger("ATK_Hand");
        IsPreparingAttack = true;
    }
    public void Hand_attack()
    {
        end_call();
        Enemy_rigi.velocity = new(get_Speed() * getDirection().x, Enemy_rigi.velocity.y);

        Attack_Hit(Attack_poi, Hand_radius);
    }


    public void Call_Tail()
    {
        //Debug.Log("Tail_ATK");
        QTE_Ctr.MoveTo(Tail.position);
        Random_QTE();
        Enemy_Animator.SetTrigger("ATK_Tail");
        IsPreparingAttack = true;
    }

    public void Tail_attack()
    {
        end_call();
        Enemy_rigi.velocity = new(get_Speed() * getDirection().x, Enemy_rigi.velocity.y);
        Attack_Hit(Attack_poi, Tail_radius);
    }


    public void Call_Jump()
    {
        if (!isGround()) return;
        end_call();
        Enemy_Animator.SetTrigger("Jump");
    }

    public void Jump()
    {
        float Jump_time = 1.0f;
        Enemy_rigi.velocity = new(Mathf.Clamp(Mathf.Abs(Pyr.transform.position.x - transform.position.x), 3, MaxSpeed) / Jump_time * getDirection().x, jumpForce);
       
    }
    

    public void Down_Attack()
    {
        CanDownAtk = true;
    }

    public void Down_Hit()
    {
        if (!CanDownAtk) return;
        Debug.Log("Down hit");

        Collider2D hit = Physics2D.OverlapBox(Bottom.position,Bottom_Size,0,PlayerMask);

        if (hit != null && hit.TryGetComponent<IDamageable>(out var DmgObj))
        {
            DmgObj.TakeDamage(getATK_Power(), transform, Knock_Back_Force);
            CanDownAtk = false;
            Debug.Log("Jhit player");
        }
        else if (isGround())
        {
            CanDownAtk = false;
            Debug.Log("is ground");
        }

        else if (hit == null)
        {
            Debug.Log("null hit");
        }

    }
    private void Attack_Hit(Transform Poi, float radius)
    {
        if (isParryDuration()) { return; }
        //Debug.Log(isParryDuration());
        Collider2D hit = Physics2D.OverlapCircle(Poi.position, radius, PlayerMask);

        if (hit != null && hit.TryGetComponent<IDamageable>(out var DmgObj))
        {
            DmgObj.TakeDamage(getATK_Power(), transform, Knock_Back_Force);
        }
    }


    private void end_call()
    {
        QTE_Ctr.HideQTE();
        IsPreparingAttack = false;
    }

    //public void turn_Direction(Transform goal_A)
    //{
    //    direc = (goal_A.position.x > transform.position.x) ? 1 : -1;
    //    transform.localScale = new Vector3(direc * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    //}

    //public bool isGround()
    //{

    //    bool isGround = Physics2D.OverlapBox(Bottom.position, Bottom_Size, 0, GroundLayer);
    //    return isGround;
    //}


    //private void MoveToTarget(Transform Target, float Stop_distacne)
    //{
    //    if ((Vector2.Distance(transform.position, Target.position) > Stop_distacne)&& isGround())
    //    {
    //        turn_Direction(Target);
    //        Enemy_rigi.velocity = new(get_Speed() * direc, Enemy_rigi.velocity.y);
    //        Enemy_Animator.SetBool("Walk", isGround());
    //    }
    //    else
    //    {
    //        Enemy_Animator.SetBool("Walk", false);
    //    }
    //}

    



    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(Bottom.position, Bottom_Size);

        if (Attack_poi == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Attack_poi.position, Tail_radius);

    }




}



