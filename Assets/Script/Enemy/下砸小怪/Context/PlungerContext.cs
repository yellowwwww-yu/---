using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using Unity.VisualScripting;
using UnityEngine;

public class PlungerContext : MonoBehaviour
{
    [Header("组件")]
    public Rigidbody2D RB;
    private PlayerCheck playerCheck;
    private AttackRangeCheck attackRangeCheck;
    public Animator animator;
    public Transform player;
    public RepulseSystem repulseSystem;
    [Header("判断")]
    public bool findPlayer;
    public bool atAttacRange;
    public bool attackCooling;
    public bool hurt = false;
    [Header("基础属性")]
    public float MaxHealth;
    public float attackCoolingTime;
    public float idleWalkSpeed;
    public float idleWalkRangeRadius;
    public float idleWalkMaxTime;
    public float chaseSpeed;
    public float AttackSpeed;
    public float AttackDuration;
    public float AttackSpeedUpDuration;
    public float ReboundDuration;
    public float StopDuration;
    public Vector2 chaseOffset;
    public float repulseResetTime;
    public event Action<Vector2> OnBound;
    public event Action StartAttack;
    [Header("属性变量")]
    [SerializeField]private float _health;
    public float Health
    {
        get
        {
            return _health;
        }
        set
        {
            _health = Mathf.Clamp(value,0,MaxHealth);
        }
    }

    private void Awake()
    {
        RB = gameObject.GetComponent<Rigidbody2D>();
        playerCheck = gameObject.GetComponentInChildren<PlayerCheck>();
        attackRangeCheck = gameObject.GetComponentInChildren<AttackRangeCheck>();
        animator = gameObject.GetComponent<Animator>();
        repulseSystem = gameObject.GetComponent<RepulseSystem>();
    }

    private void Start()
    {
        Health = MaxHealth;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Vector2 curVelocity = RB.velocity;
        // Vector2 normal = collision.contacts[0].normal;
        // Vector2 reBoundVelocity = Vector2.Reflect(curVelocity,normal);
        Vector2 reBoundVelocity = Vector2.up*AttackSpeed*0.3f;
        OnBound?.Invoke(reBoundVelocity);
        Debug.Log("Bound");
    }

    private void Update()
    {
        if (playerCheck.hasPlayer)
        {
            findPlayer = playerCheck.hasPlayer;
        }        
        atAttacRange = attackRangeCheck.hasPlayer;
    }

    public void Attack()
    {
        StartAttack?.Invoke();
    }

    public void Death()
    {
        gameObject.SetActive(false);
    }
}
