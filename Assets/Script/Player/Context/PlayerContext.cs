using System.Collections;
using System.Collections.Generic;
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
    [Header("属性值")]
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
    public Vector2 AttackDirection;
    public State curState;
    [Header("判断")]
    public Vector2 FaceDirection;
    public bool OnFloor = false;
    public bool OnWall = false;
    public bool hurt = false;
    public bool hit = false;
    public bool attackEnd = false;
    public bool attackCooling => coolingTime>0;
    private float coolingTime = 0;
    public float maxCoolingTime = 0.45f;
    public bool combo => comboTime>0;
    private float comboTime = 0;
    public float maxComboTime = 1;

    private void Awake()
    {
        RB = gameObject.GetComponent<Rigidbody2D>();
        curve = gameObject.GetComponent<Curve>();
        moveController = gameObject.GetComponent<MoveController>();
        animator = gameObject.GetComponent<Animator>();
    }

    private void Update()
    {
        SetAnimation();
        FaceDirection = (Vector2)transform.localScale;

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
