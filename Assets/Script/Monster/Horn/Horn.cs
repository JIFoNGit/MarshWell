using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Horn : Enemy_Base
{
    public Transform Enemy_Atk_Poi;
    private Animator Enemy_Animator;

    private float Horn_speed = 2f;
    private float Sprint_speed = 5f;
    public bool Horn_Attacked=false;
    private bool IsSprint=false;

    public bool PlayerHIt;
    public bool WallHIt;
    public float Hitting_Ti;


    protected override void Awake()
    {
        base.Awake();
        Enemy_Animator = GetComponentInChildren<Animator>();


        
       
    }

    protected override void Start()
    {
        base.Start();
        set_Speed(Horn_speed);
        attack_distance = 7f;

        setDetectRange(7f);
        Attack_last_time_1_CD = 1.0f;


        
        Range = 7f;
        HP = 50;
        setATK_Power(12);
        QTE_Ctr.HideQTE();

        root = new Selector(new List<BT_Node>
        {
            new Selector(new List<BT_Node>
            {
                new Sequence(new List<BT_Node>
                {
                    new IsParryNode(this),
                    new ParryActNode(this)
                }),


            }),

            new Sequence(new List<BT_Node>
            {
                new IsCombatNode(this),

                new Selector(new List<BT_Node>
                {
                    new Sequence(new List<BT_Node>
                    {
                        new CanAttack(this),
                        new inAtkRangeNode(this),
                        new PrepareNode(this),
                        new WaitNode(Preparing_Time),
                        new HorSprintNode(this),
                        new IsSprinting(this),
                        new WaitNode(Hitting_Ti),
                        new HorEndSprtNode(this),
                    }),

                    new ChaseNode(this),

                }),



            }),


            new PatrolNode(this)
        });



    }

    public float conuter;
    void Update()
    {
        

        conuter += Time.deltaTime;

        if (conuter >= 1f)
        {
            conuter = 0f;

            //Debug.Log("inAttackRange:" + inAttackRange()+ "\nCanAttack:" + CanAttack(GetATKLastTime_1(), GetATKCD_1()));
        }




        Enemy_Animator.SetFloat("Move_Speed", get_Speed());

        UpdateCombatState();
        
        
        root.Tick();


    }


    //Attack
    private float Preparing_Time = 1f;
    
        
    public override void PrepareATK()
    {
        base.PrepareATK();
        set_Speed(0);
    }

    public override void Parryed()
    {
        base.Parryed();
        
    }


    public void Horn_Sprint()
    {
        if (IsSprint) return;

        IsSprint =true;
        Horn_Attacked = false;
        set_Speed(Sprint_speed);
        IsPreparingAttack =true;
        QTE_Ctr.HideQTE();
    }

    public void End_SPrint()
    {
        IsSprint = false;
        set_Speed(Horn_speed);
        IsPreparingAttack=false;
        Attack_last_time_1=Time.time;
    }

    public bool is_Sprint()
    {
        return IsSprint;
    }



    public Collider2D hit;
    public void HornHit()
    {
        hit = Physics2D.OverlapBox(Enemy_Atk_Poi.position, new Vector2(1, 1), 0f, PlayerMask); //get pyr cld2 to hit
        // is hit something?
        PlayerHIt = hit != null;
        WallHIt = Physics2D.OverlapBox(Enemy_Atk_Poi.position, new Vector2(1, 1), 0f, ObstacleMask);

    }


    


    void OnDrawGizmos()
    {
        if (Enemy_Atk_Poi == null) return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(Enemy_Atk_Poi.position, new Vector2(1, 1));

        Vector2 direc = getDirection();
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)direc * detectRange);
    }

}
