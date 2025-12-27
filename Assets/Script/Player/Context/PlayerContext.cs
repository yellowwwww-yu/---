using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using JetBrains.Rider.Unity.Editor;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerContext : MonoBehaviour
{
    [Header("组件")]
    public Rigidbody2D RB;
    public Curve curve;
    public MoveController moveController;
    public Animator animator;
    public RepulseSystem repulseSystem;
    public SpriteRenderer SP;
    public PlayerHurtBox hurtBox;
    [Header("属性值")]
    public int MaxHealth;
    public float MaxEnergy;
    public float recoverHealth;
    public float recoverEnergy;
    public float WalkSpeed;
    public float RunSpeed;
    public float JumpForce;
    public float RushSpeed;
    public float DownAttackRecoil;
    public float UpAttackRecoil;
    public float NormalAttackRecoil;
    public float GravityScale = 2.5f;
    public float AttackDuration = 0.4f;
    public float RushDuration = 0.2f;
    public float VirtualizeDuration = 1f;
    public float HurtDuration;
    public Vector2 AttackDirection;
    public State curState;
    [Header("属性变量")]
    // private PlayerModel model;
    private PlayerView view;
    public ModelControl modelControl;
    [Header("判断")]
    public Vector2 FaceDirection;
    public bool OnFloor = false;
    public bool OnWall = false;
    public bool hurt = false;
    public bool virtualize = false;
    public bool hit = false;
    public bool attackEnd = false;
    public bool attackCooling => coolingTime>0;
    private float coolingTime = 0;
    public float maxCoolingTime = 0.45f;
    public bool combo => comboTime>0;
    private float comboTime = 0;
    public float maxComboTime = 1;
    public float virtualizeTime = 0;

    private void Awake()
    {
        RB = gameObject.GetComponent<Rigidbody2D>();
        curve = gameObject.GetComponent<Curve>();
        moveController = gameObject.GetComponent<MoveController>();
        animator = gameObject.GetComponent<Animator>();
        repulseSystem = gameObject.GetComponent<RepulseSystem>();
        SP = gameObject.GetComponent<SpriteRenderer>();
        hurtBox = gameObject.GetComponentInChildren<PlayerHurtBox>();
    }

    private void Start()
    {
        // model = PlayerModel.instance;
        modelControl = new ModelControl(PlayerModel.instance);
        if (UIManager.instance != null)
        {
            view = UIManager.instance.playerView;
            view.Bind(PlayerModel.instance);
        }        
    }

    private void Update()
    {
        SetAnimation();
        FaceDirection = (Vector2)transform.localScale;

        if (virtualize)
        {
            virtualize = false;
            StartCoroutine(Virtualize());
        }

        if (comboTime > 0)
        {
            comboTime -= Time.deltaTime;
        }
        if (coolingTime > 0)
        {
            coolingTime -= Time.deltaTime;
        }
    }

    public void StartCombo()
    {
        comboTime = maxComboTime;
    }
    public void ResetCombo()
    {
        comboTime = 0;
    }

    public void StartAttackCooling()
    {
        coolingTime = maxCoolingTime;
    }

    IEnumerator Virtualize()
    {
        hurtBox.Disable();
        while (virtualizeTime < VirtualizeDuration)
        {            
            SP.material.SetFloat("_FlashAmount",0.7f);
            yield return new WaitForSeconds(0.15f);
            SP.material.SetFloat("_FlashAmount",0);
            yield return new WaitForSeconds(0.15f);
            virtualizeTime += 0.3f;
        }
        virtualizeTime = 0;
        SP.material.SetFloat("_FlashAmount",0);
        hurtBox.Enable();
    }

    //闪白
    private void SetSP()
    {
        SP.material.SetFloat("_FlashAmount",1);
        StartCoroutine(ResetColor());
    }
    IEnumerator ResetColor()
    {
        yield return new WaitForSeconds(0.25f);
        SP.material.SetFloat("_FlashAmount",0);
    }


    private void SetAnimation()
    {
        animator.SetFloat("velocityY",RB.velocity.y);
    }

    public void CreatNormalDaoguang()
    {
        Plant.instance.CreatAttackEffcet(transform,"normal");
    }

    public void CreatComboDaoguang()
    {
        Plant.instance.CreatAttackEffcet(transform,"combo");
    }

    public void CreatDownDaoguang()
    {
        Plant.instance.CreatAttackEffcet(transform,"down");
    }

    public void CreatUpDaoguang()
    {
        Plant.instance.CreatAttackEffcet(transform,"up");
    }

    public void AttackEnd()
    {
        attackEnd = true;
    }
}
