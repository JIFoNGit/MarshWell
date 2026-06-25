using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEditor.Compilation;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour,IDamageable
{
    //Player setting
    public Rigidbody2D PlayerRigi;
    private float Pyr_Scale = 0.1f;
    //private float Pyr_Max_HP;
    //private float Pyr_HP;
    //private Vector3 Pyr_Respawn_point;
    //private int Pyr_RespID;
    //private float Pyr_Atk_Power;

    //private float Pyr_Knock_Back_Force=.5f;

    public PyrState Pyr_State = new PyrState();
    public PyrAttribute Pyr_Attribute = new PyrAttribute();

    
    //private byte potion_count;
    //private float potion_recover;

    // Movement-related values
    //private float JumpForce=8f;
    //private float RunSpeed=4;
    private Vector2 Pyr_Vec2;
    



    //Attack setting
    private RaycastHit2D[] hits;
    [SerializeField] private LayerMask Enemy_Layer;
    private Transform Pyr_Atk_Poi;
    private float Pyr_Atk_radius = 1f;
    private float Pyr_Atk_Angle = 360f;
   
    //Attack cool-down
    private float Pyr_Atk_CD=1;
    private float Pyr_last_Atk=0;

    //Lock time
    private bool is_Lock=false;
    private float Lock_timer;

    //hit-effect
    [SerializeField] private SpriteRenderer Pyr_sprite;
    [SerializeField] private Material Lit_Mat;      
    [SerializeField] private Material Hit_Flash_Mat;  
    public float Flash_Duration = 0.2f;


    // groundbox
    [SerializeField]private LayerMask Ground_Layer;
    private Vector2 GroundBoxsize = new Vector2(.3f, .2f);
    private Vector2 GroundBoxPsi;
    private bool WasGrounded = false;
    private bool isGrounded;


    //WallTouch
    [SerializeField] private LayerMask Wall_Layer;
    private Vector2 WallBoxsize = new Vector2(.25f, .5f);
    private Transform WallBoxPoi;
    public float Wall_SlideSpeed;

    //Animation
    private Animator Pyr_animator;
    [SerializeField] private AnimationClip H_ATK_Clip;
    [SerializeField] private AnimationClip L_ATK_Clip;

    //*********************************************START*********************************************
    void Start()
    {
        PlayerRigi = GetComponent<Rigidbody2D>();
        WallBoxPoi = GameObject.Find("Front").transform;
        Pyr_Atk_Poi = GameObject.Find("Front_AtkPoi").transform;

        //event
        Resp_Manger.Instance.RespownActicated += Full_HP;
        
        
        
        Pyr_State.hp=Pyr_Attribute.MaxHP;

        //potion_count = 5;
        //potion_recover = 2;
             
        Pyr_animator = GetComponentInChildren<Animator>();

        Pyr_sprite=GetComponentInChildren<SpriteRenderer>();



        SaveManager.Instance.LoadPlayer();
        Resp_Manger.Instance.SetCurrentRespawn(Pyr_State.RespPointID);

    }


    //*********************************************UPDATE*********************************************
    void Update()
    {
        Pyr_animator.SetBool("Lock_time", in_Lock_time());
        if (in_Lock_time())
        {
            Lock_timer-= Time.deltaTime;
            if (Lock_timer<0) is_Lock = false;

            return;
        }
        isGrounded = Pyr_isGround();
        if(isGrounded && !WasGrounded)
        {
            OnLanding();
        }

        WasGrounded = isGrounded;

        Gravity_ctr();

        Pyr_Move();
        Pyr_animator.SetFloat("Down", PlayerRigi.velocity.y);
        Pyr_animator.SetBool("isGround", Pyr_isGround());
        

    }

    //*********************************************MoveInput*********************************************

    public void Pyr_Jump(InputAction.CallbackContext ctx)
    {
        if (isDashing)
        {
            Debug.Log("dash");
            return;
        }
        if (ctx.performed && Pyr_isGround() && !in_Lock_time())
        {
            PlayerRigi.velocity=new Vector2(PlayerRigi.velocity.x,Pyr_Attribute.JumpForce);
            Pyr_animator.SetTrigger("Jump");
        }
        
    }

    public void Pyr_MoveInput(InputAction.CallbackContext ctx)
    {
        Pyr_Vec2 = ctx.ReadValue<Vector2>();//read move input 
        if (isDashing)
        {
            return;
        }
        if (ctx.canceled && Pyr_isGround())
        {
            PlayerRigi.velocity = new Vector2(0, PlayerRigi.velocity.y);
        }
        
        
    }

    public void Pyr_Move()
    {

        if (in_Lock_time() || isDashing)
        {
            Pyr_animator.SetFloat("Walking", 0);
            return;
        }
        //move area
       
        if ( Pyr_Vec2 != Vector2.zero)
        {
            //direction
            if(Pyr_Vec2.x != 0)
            {
                transform.localScale = (Pyr_Vec2.x > 0) ? new Vector3(Pyr_Scale, Pyr_Scale, Pyr_Scale) : new Vector3(-Pyr_Scale, Pyr_Scale, Pyr_Scale);
            }
            

            Wall_SlideSpeed = (!Pyr_isTouchWall()) ? 1 : 0;
           
            PlayerRigi.velocity = new(Pyr_Vec2.x * Pyr_Attribute.RunSpeed * Wall_SlideSpeed, PlayerRigi.velocity.y);
        }
        Pyr_animator.SetFloat("Walking", Mathf.Abs(Pyr_Vec2.x));

    }

    
    public void Pyr_DashInput(InputAction.CallbackContext ctx)
    {
        
        if (ctx.performed && DashCDReady && canDash && !isDashing)
        {
            StartCoroutine(PyrDash());
        }
    }


    private float DashSpeed=30;
    private float dashDuration = .1f;
    private float brakeDuration = 0.2f;
    private bool isDashing;
    private float DashCD=.5f;
    private bool DashCDReady = true;
    private bool canDash = true;
    public IEnumerator PyrDash()
    {
        isDashing = true;
        canDash = Pyr_isGround();


        float timer=0f;
        float dir = getDirection().x;

        Pyr_animator.SetBool("isDashing", isDashing);

        while (timer < dashDuration)
        {
            PlayerRigi.velocity = new Vector2(dir*DashSpeed,0f);
            timer += Time.deltaTime;
            yield return null;
        }

        float brakeTimer = 0f;
        while(brakeTimer < brakeDuration) 
        {
            float t = brakeTimer / brakeDuration;
            float curSpeed = Mathf.Lerp(DashSpeed, 0, t);
            PlayerRigi.velocity=new Vector2(curSpeed*dir,0f);
            brakeTimer += Time.deltaTime;
            yield return null;
        }
        
        isDashing = false;
        DashCDReady=false;
        Pyr_animator.SetBool("isDashing", isDashing);

        StartCoroutine(DashCooldown());

        

    }
    private void OnLanding()
    {
        canDash = true;
        //jumpcount;
    }


    private IEnumerator DashCooldown()
    {
        yield return new WaitForSeconds(DashCD);
        DashCDReady = true;
    }

    //*********************************************AttackInput*********************************************
    public void Pyr_H_AttackInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && Pyr_Atk_CD < Time.time - Pyr_last_Atk && Pyr_isGround()&&!in_Lock_time())
        {
            is_Lock = true;
            Lock_timer = H_ATK_Clip.length;
            Pyr_animator.SetTrigger("H_ATK");

            StartCoroutine(Pyr_Attack_Circle(Pyr_Atk_Poi.position, Pyr_Atk_radius, Enemy_Layer, QTE_Type.Blue));
            Pyr_last_Atk = Time.time;
        }
    }

    public void Pyr_L_AttackInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && Pyr_Atk_CD < Time.time - Pyr_last_Atk && Pyr_isGround() && !in_Lock_time())
        {
            is_Lock = true;
            Lock_timer = L_ATK_Clip.length;
            Pyr_animator.SetTrigger("L_ATK");

            StartCoroutine(Pyr_Attack_Circle(Pyr_Atk_Poi.position, Pyr_Atk_radius, Enemy_Layer, QTE_Type.Red));
            Pyr_last_Atk = Time.time;
        }
    }

    public IEnumerator Pyr_Attack_Circle(Vector3 position, float Atk_radius, LayerMask Eny_Layer, QTE_Type Atk_Type)
    {
        yield return new WaitForSeconds(0.05f);
        //Debug.Log("attack");

        Collider2D[] hits = Physics2D.OverlapCircleAll(position, Atk_radius, Eny_Layer);

        Vector2 Pyr_forward = transform.right * Mathf.Sign(transform.localScale.x);

        foreach (var hit in hits)
        {
            Vector2 DirToTarget = (hit.transform.position - position).normalized;

            float Target_angle = Vector2.Angle(Pyr_forward, DirToTarget);



            if (Target_angle < Pyr_Atk_Angle / 2)
            {
                if (hit.TryGetComponent<IDamageable>(out var DmgOBJ))
                {
                    if (hit.TryGetComponent<Enemy_Base>(out var enemy))
                    {
                        if (enemy.IsPreparingAttack && Atk_Type == enemy.CurrentQTE)
                        {
                            enemy.Parryed();
                            DmgOBJ.TakeDamage(Pyr_Attribute.AtkPower, transform, Pyr_Attribute.KnockBackForce);
                            Debug.Log("Parry");
                        }
                        else DmgOBJ.TakeDamage(Pyr_Attribute.AtkPower,transform, 0);
                    }
                }
            }
        }
    }


    //*********************************************HealInput*********************************************
    public void Pyr_HealingInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            if (Pyr_Attribute.PotionCount > 0 && !HPisFulled())
            {
                Debug.Log("Heal");
                Healing(Pyr_Attribute.PotionRecover);
                Pyr_Attribute.ConsumePotion();
            }
            else if (Pyr_Attribute.PotionCount <= 0)
            {
                Debug.Log("not enough");
            }
            else {
                Debug.Log("HPisFulled");
            }
        }
    }

    //*********************************************InteractionButton*********************************************
    public void Pyr_InteractionButton(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && currentInteractable!=null)
        {
            Debug.Log("InteractionButton");
            currentInteractable.Interaction_Funcion();
        }
    }

    private IInteraction currentInteractable;

    public void SetInteractable(IInteraction interaction)
    {
        currentInteractable = interaction;
    }

    public void ClearInteractable(IInteraction interaction)
    {
        if (currentInteractable == interaction) currentInteractable = null;
    }

    //*********************************************Down*********************************************
    public void Pyr_DownInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            Debug.Log("Down");
        }
    }
    //Gravity
    private void Gravity_ctr()
    {
        if (isDashing)
        {
            PlayerRigi.gravityScale = 0;
            return;
        }
        float t = Mathf.InverseLerp(5f, -5f, PlayerRigi.velocity.y);
        PlayerRigi.gravityScale = Mathf.Lerp(1f, 2.5f, t);
    }
    
    
    
    //isGround & isWall

    public bool Pyr_isGround()
    {
        GroundBoxPsi = GameObject.Find("Feet").transform.position;
        bool isGround = Physics2D.OverlapBox(GroundBoxPsi, GroundBoxsize, 0, Ground_Layer);
        return isGround;
    }

    public bool Pyr_isTouchWall()
    {
        bool isWall = Physics2D.OverlapBox(WallBoxPoi.position, WallBoxsize, 0, Wall_Layer);
        return isWall;
    }

    //Show range
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(GroundBoxPsi, GroundBoxsize);
        if (Pyr_Atk_Poi == null) return;
        Gizmos.color = new Color(1f, 0f, 0f, 0.3f); 

        Vector3 pos = Pyr_Atk_Poi.position;
        Vector3 forward = transform.right * Mathf.Sign(transform.localScale.x);



        // Attack range
        int segments = 20; 
        float halfAngle = Pyr_Atk_Angle / 2f;

        Vector3 prevPoint = pos + Quaternion.Euler(0, 0, -halfAngle) * forward * Pyr_Atk_radius;

        for (int i = 1; i <= segments; i++)
        {
            float angle = -halfAngle + (Pyr_Atk_Angle / segments) * i;
            Vector3 nextPoint = pos + Quaternion.Euler(0, 0, angle) * forward * Pyr_Atk_radius;
            Gizmos.DrawLine(pos, nextPoint);       
            Gizmos.DrawLine(prevPoint, nextPoint); 
            prevPoint = nextPoint;
        }
    }


    
    //*********************************************IDamageable*********************************************
    public virtual void TakeDamage(float dmg, Transform Atker, float Knock_Back_Force)
    {
        Vector2 dir = (transform.position - Atker.position).normalized;

        Player_knock_back(dir, Knock_Back_Force);
        Pyr_State.hp-= dmg;
        
        Pyr_hit_Flash();
        if (Pyr_State.hp <= 0)
        {
            Dead();
        }
    }

    public virtual float getCurrentHP()
    {
        return Pyr_State.hp;
    }

    public virtual void Dead()
    {
        //Destroy(this.gameObject);
        Pyr_Respawn();
    }


    //*********************************************HP_UI*********************************************
    public float getPyr_MaxHP()
    {
        return Pyr_Attribute.MaxHP;
    }

    public void Healing(float Heal)
    {
        Pyr_State.hp=Mathf.Min(Pyr_State.hp+Heal,Pyr_Attribute.MaxHP);
        
    }
    public void Full_HP()
    {
        Pyr_State.hp=Pyr_Attribute.MaxHP ;
        Pyr_Attribute.FullPoiton();
    }
    public bool HPisFulled()
    {
        return (Pyr_State.hp == Pyr_Attribute.MaxHP);
    }

    //*********************************************Knock_back*********************************************
    private void Player_knock_back(Vector3 dirc ,float Knock_Back_Force)
    {
        //transform.position += dirc * Knock_Back_Force;
        Vector2 dir = dirc;
        PlayerRigi.position += dir * Knock_Back_Force;
    }

    public Vector3 getDirection()
    {
        return transform.right * Mathf.Sign(transform.localScale.x);
    }

    private bool in_Lock_time()
    {
        return is_Lock;
    }

    

    ///*********************************************hit_Flash*********************************************
    public void Pyr_hit_Flash()
    {
        StartCoroutine(hit_Flash());
    }

    private IEnumerator hit_Flash()
    {
        Pyr_sprite.material = Hit_Flash_Mat;
        yield return new WaitForSeconds(Flash_Duration);
        Pyr_sprite.material = Lit_Mat;
    }

    ///*********************************************Respawn*********************************************
    private void Pyr_Respawn()
    {

        RespawnPoint point= Resp_Manger.Instance.GetResPoi(Pyr_State.RespPointID);
        transform.position=point.GetPositon();
        Full_HP();
        
    }

    public void Load_Player(PlayerSaveData data)
    {

        
        //Pyr_State.hp=data.current_HP;
        //Pyr_State.setRespPointID(data.RespPointID);

        //Pyr_Attribute.SetMaxHP(data.maxHP);
        //Pyr_Attribute.AtkPower = data.AtkPower;
        //Pyr_Attribute.RunSpeed=data.runSpeed;
        //Pyr_Attribute.JumpForce = data.jumpForce;
        //Pyr_Attribute.KnockBackForce=data.knockBackForce;
        //Pyr_Attribute.PotionMax=data.potionMax;
        //Pyr_Attribute.PotionRecover=data.potionRecover;

        Pyr_State.LoadForm(data);
        Pyr_Attribute.LoadFrom(data);

        Pyr_Respawn();
    }

    public PlayerSaveData Save_Player()
    {
        Debug.Log("Pyr_State.RespPointID="+Pyr_State.RespPointID);
        return new PlayerSaveData
        {            
            //current_HP = Pyr_State.hp,            
            RespPointID = Pyr_State.RespPointID,
            
            maxHP = Pyr_Attribute.MaxHP,
            AtkPower = Pyr_Attribute.AtkPower,
            runSpeed = Pyr_Attribute.RunSpeed,
            jumpForce = Pyr_Attribute.JumpForce,
            knockBackForce = Pyr_Attribute.KnockBackForce,
            potionMax = Pyr_Attribute.PotionMax,
            potionRecover = Pyr_Attribute.PotionRecover,
        };
    }


    public void Load(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            SaveManager.Instance.LoadPlayer();
        }
    }

    private void OnDestroy()
    {
        Resp_Manger.Instance.RespownActicated -= Full_HP;
    }
}

