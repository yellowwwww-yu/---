using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerAttack : PlungerState
{
    private Vector2 targetPos;
    private bool attack = false;
    private float time = 0;
    private Vector2 startPos;
    private Vector2 dir;
    private AnimationCurve SpeedCurve = AnimationCurve.EaseInOut(0,0,1,1);
    public PlungerAttack(PlungerContext cxt, PlungerStateMachine stateMachine) : base(cxt, stateMachine)
    {
    }

    public override void OnEnter()
    {
        cxt.RB.velocity = Vector2.zero;
        cxt.animator.Play("PlungerReadyAttack");
        targetPos = (Vector2)cxt.player.position;   
        startPos = cxt.transform.position;
        dir = (targetPos-startPos).normalized;
        cxt.OnBound += ReBound;     
        cxt.StartAttack += Attack;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (time > cxt.AttackDuration)
        {
            attack = false;
            time = 0;
            stateMachine.ChangeState("stopAttack");
        }
    }

    public override void OnFixedUpdate()
    {
        if (cxt.hurt)
        {
            return;
        }
        if (attack)
        {
            float process = time/cxt.AttackSpeedUpDuration;
            float rote = SpeedCurve.Evaluate(process);
            cxt.RB.velocity = dir*cxt.AttackSpeed*rote;
            time += Time.fixedDeltaTime;
        }
    }

    public override void OnExit()
    {
        time = 0;
        attack = false;
        cxt.OnBound -= ReBound;     
        cxt.StartAttack -= Attack;
    }

    public void Attack()
    {
        attack = true;
        cxt.animator.Play("PlungerAttack");
    }

    private void ReBound(Vector2 reBoundVelocity)
    {
        attack = false;
        cxt.RB.velocity = reBoundVelocity;
        stateMachine.ChangeState("reBound");
    }
}
