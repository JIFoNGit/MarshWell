using System.Collections;
using UnityEngine;


public class Enemy_Base : MonoBehaviour,IDamageable
{
    //Playery info
    protected Transform Pyr;

    //Enemy info

    protected Rigidbody2D Enemy_rigi;
    [SerializeField] private float speed=2f;
    [SerializeField] private protected float HP = 20f;
    [SerializeField] private protected float Atk_Power = 2f;
    [SerializeField] protected float Knock_Back_Force = .4f;
    protected bool isKnockBack=false;
    

    //hit_flash
    [SerializeField] private SpriteRenderer Enemy_sprite;
    [SerializeField] private Material Lit_Mat;       
    [SerializeField] private Material Hit_Flash_Mat;  
    public float Flash_Duration = 0.2f;
    

    //Parry
    public bool IsPreparingAttack {  get; protected set; }
    public bool IsAttacking=false;
    protected float Lock_Timer=-10;
    protected float Parryed_Duration=0.5f;
    public bool isParryed=false;

    [Header("Enemy Setting")]
    //[SerializeField] private float destroyDelay = 0.5f; 
    [SerializeField] private DropItemMenu drop_List;
    //[SerializeField] private List<Drop_Base> drop_List;

    //QTE
    protected QTE_Icon QTE_Ctr;

    protected BT_Node root;

    public enum MainState {
        Idle,
        Prepare,
        Move,
        Attack,
        Dead

    }


    protected virtual void Awake()
    {
        Enemy_sprite=GetComponentInChildren<SpriteRenderer>();
        
    }


    protected virtual void Start()
    {
        Attack_last_time_1 = -Attack_last_time_1_CD; //CD Reset


        Pyr = GameObject.FindWithTag("Player").transform;
        Enemy_rigi = GetComponent<Rigidbody2D>();

        QTE_Ctr = GetComponentInChildren<QTE_Icon>();
        QTE_Ctr.HideQTE();


    }



    //Patrol 
    public Transform Start_poi;
    public Transform final_poi;

    protected private bool Go_Final = true;
    protected private Vector2 Goal_poi;
    protected private bool IsBattling=false;
    protected float Range=6;
    protected float touch_distance = .9f ;
    protected float attack_distance = 1f;



    //Time and cold-down
    protected float Attack_last_time_1_CD = 2.0f;
    public float Attack_last_time_1;



    //QTE
    public QTE_Type CurrentQTE;

    //move area
    protected void MoveTo(Vector2 poi)
    {
        float direc = (poi.x > transform.position.x) ? 1 : -1;
        if (GetDistance(poi) > 0.5){
            transform.localScale = new Vector3(direc * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            Enemy_rigi.velocity = new(speed * direc, Enemy_rigi.velocity.y);
        }
        
    }
    public void MoveForward()
    {
        float dir = Mathf.Sign(transform.localScale.x);
        Enemy_rigi.velocity = new Vector2(speed * dir, Enemy_rigi.velocity.y);
    }



    public void StopMove()
    {
        set_Speed(0);
        Enemy_rigi.velocity = Vector2.zero;
    }

    public virtual void PatrolNew(Vector2 start_poi, Vector2 final_poi)
    {
        Goal_poi =(Go_Final ? final_poi : start_poi);
        if (GetDistance(Goal_poi) > touch_distance)
        {
            MoveTo(Goal_poi);
        }
        else Go_Final = !Go_Final;
    }
    



    //Battle area
    public void chase()
    {
        if (GetDistance(Pyr.transform.position) < attack_distance) return;
        MoveTo(Pyr.transform.position);
    }

    public bool InCombat()
    {
        return (IsBattling);
    }

    protected void DecideAction()
    {
        if (ActionLock())
        {
            //Debug.Log(isKnockBack + ""+ isParryDuration()+""+ IsPreparingAttack +""+ IsAttacking);
            return;
        }
        if (InCombat())
        {           
            if (inAttackRange())
            {
                TryAttack(ref Attack_last_time_1, Attack_last_time_1_CD);
            }
            else
            {
                chase();
            }
        }
        else PatrolNew(Start_poi.position, final_poi.position);
    }




    public bool Player_in_Range(float range)
    {
        if (GetDistance(Pyr.position)< range) return true;
        return false;
    }

    public bool inAttackRange()
    {
        return GetDistance(Pyr.position) < attack_distance;
    }


    protected float GetDistance(Vector2 pos)
    {
        return Vector2.Distance(transform.position, pos);
    }



    protected float detectRange = 1f;
    [SerializeField] protected LayerMask PlayerMask;
    [SerializeField] protected LayerMask ObstacleMask;

    protected bool Sight_Line()
    {
        Vector2 direc = getDirection(); //Vector2(1.0,0.0)*(1 or -1)
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direc,detectRange,PlayerMask|ObstacleMask);
        // PlayerMask | ObstacleMask 0010 0000 0100 (二進位) 用於判斷圖層遮罩

        if (hit) if (((1 << hit.collider.gameObject.layer) & PlayerMask) != 0) return true;
        // 1 << PlayerMask 二進位 0010 0000 0100 用於 PlayerMask
        return false;
    }

    public void setDetectRange(float r)
    {
        detectRange= r;
        Range = r + 2;
    }

    protected Vector2 LastSeenPos;
    private float LostTimer;
    private float LostTime=5;
    protected virtual void UpdateCombatState()
    {
        
        if (!InCombat())
        {
            if (Sight_Line())
            {
                IsBattling = true;
            }
        }
        else
        {
            if(Sight_Line())
            {
                LastSeenPos = Pyr.position;
                LostTimer=0;

            }
            else
            {
                LostTimer += Time.deltaTime;
            }

            if (!Player_in_Range(Range)|| LostTimer > LostTime)
            {
                IsBattling = false;
            }
        }
    }

    protected bool ActionLock()
    {
        return (isKnockBack || isParryDuration()||IsPreparingAttack|| IsAttacking);
    }

    protected void Investigate()
    {
        MoveTo(LastSeenPos);
    }

    protected void Dash(float x, float y)
    {
        Vector2 offset = new Vector2(x, y);
        //Enemy_rigi.MovePosition(Enemy_rigi.position + offset);
        Enemy_rigi.position += offset;
    }

    public void turn_Direction(Transform goal_A)
    {
        float direc = (goal_A.position.x > transform.position.x) ? 1 : -1;
        transform.localScale = new Vector3(direc * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }




    //******************************************Atk_damage******************************************

    public float GetATKLastTime_1()
    {
        return Attack_last_time_1;
    }

    public float GetATKCD_1()
    {
        return Attack_last_time_1_CD;
    }
    public void SetATKlast_1(float ti)
    {
        Attack_last_time_1= ti;
    }



    public virtual void TryAttack(ref float last_time, float last_time_CD)
    {
        if (last_time_CD <  Time.time - last_time)
        {
            //StartCoroutine(Attack());
            AttackNew();
            last_time = Time.time;
        }
    }
    public virtual bool CanAttack(float last_time, float last_time_CD)
    {
        return last_time_CD <= Time.time - last_time;
    }

    public virtual void PrepareATK()
    {
        CurrentQTE = (QTE_Type)UnityEngine.Random.Range(0, 2);
        QTE_Ctr.ShowQTE(CurrentQTE);
        IsPreparingAttack = true;
        IsAttacking = true;
        turn_Direction(Pyr);
    }

    public virtual void AttackNew()
    {
        PrepareATK();
        
    }

    

    protected virtual IEnumerator Attack()
    {
        yield return null;
    }

    protected void setATK_Power(float power)
    {
        Atk_Power = power;
    }

    public float getATK_Power()
    {
        return Atk_Power; 
    }

    
    protected void set_Speed(float num)
    {
        speed = num;
    }

    public float get_Speed()
    {
        return speed;
    }


    //******************************************IDamageable******************************************
    public virtual void TakeDamage(float dmg,Transform Atker, float Knock_Back_Force)
    {
        HP -= dmg;
        if (HP <= 0)
        {
            Dead();
            return;
        }
        //Debug.Log("takeDMG");
        Vector2 dir = (transform.position - Atker.position).normalized;

        transform.localScale = new Vector3(Mathf.Sign(-dir.x) * Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        Enemy_hit_Flash();
        StartCoroutine(Enemy_knock_back(dir,Knock_Back_Force));        
        
    }

    public virtual float getCurrentHP()
    {
        return HP;
    }


    public virtual void Dead()
    {
        Vector3 dropPos=transform.position;
        Drop_item(dropPos);
        Destroy(gameObject);

    }

    

    //*********************************************knock_back*********************************************
    public Vector3 getDirection()
    {
       
        return transform.right * Mathf.Sign(transform.localScale.x);
    }

    public float getKnock_Back_Force()
    {
        return Knock_Back_Force;
    }

    
    private IEnumerator Enemy_knock_back(Vector2 dirc, float Knock_Back_Force)
    {
        isKnockBack = true;   
        Enemy_rigi.velocity = Vector2.zero;
        float dir = dirc.x >= 0 ? 1f : -1f;
        Dash(dir * Knock_Back_Force, 0);
        //Enemy_rigi.MovePosition(Enemy_rigi.position+dirc*Knock_Back_Force);
        //Debug.Log(dir * Knock_Back_Force);


        yield return new WaitForSeconds(.1f);
        isKnockBack = false;

    }

    public Rigidbody2D getMosRigi()
    {
        return Enemy_rigi;
    }


    //*********************************************hit_flash*********************************************
    

    public void Enemy_hit_Flash()
    {
        StartCoroutine(hit_Flash());
    }

    private IEnumerator hit_Flash()
    {
        Enemy_sprite.material=Hit_Flash_Mat;
        yield return new WaitForSeconds(Flash_Duration);
        Enemy_sprite.material=Lit_Mat;
    }

    //*********************************************Parry*********************************************
    public bool isParryDuration()
    {
        if (Parryed_Duration > Time.time - Lock_Timer) return true; else return false;
    }
    
    public virtual void Parryed()
    {
        isParryed= true;
        Lock_Timer = Time.time;
        QTE_Ctr.HideQTE();
 
    }


    //*********************************************Debug*********************************************

    void OnDrawGizmos()
    {
        Vector2 direc = getDirection();
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)direc * detectRange);
    }


    //*********************************************DROP*********************************************
    private void Drop_item(Vector3 position)
    {
        foreach (var drop in drop_List.items) //items 
        {
            for(int i =0; i< drop.Drop_amount; i++)
            {
                //var prefab = Resources.Load<GameObject>($"Prefab/Item/{drop.item.prefab_Name}");
                //if (prefab != null)
                //{
                //    Instantiate(prefab, position, Quaternion.identity);
                //}


                Instantiate(drop.item.prefab, position, Quaternion.identity);
            }
        }
    }
    //*********************************************DROP*********************************************

    public void Random_QTE()
    {
        CurrentQTE = (QTE_Type)UnityEngine.Random.Range(0, 2);
        QTE_Ctr.ShowQTE(CurrentQTE);
    }
    
}


