using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerRebound : PlungerState
{
    private float time;
    private AnimationCurve SpeedCurve = AnimationCurve.EaseInOut(0,1,1,0);
    public PlungerRebound(PlungerContext cxt, PlungerStateMachine stateMachine) : base(cxt, stateMachine)
    {
    }

    public override void OnEnter()
    {
        cxt.animator.Play("PlungerRebound");
        time = 0;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
    }

    public override void OnFixedUpdate()
    {
        float process = time/cxt.ReboundDuration;
        float rate = SpeedCurve.Evaluate(process);
        cxt.RB.velocity *= rate;
        time += Time.fixedDeltaTime;
        if (time > cxt.ReboundDuration)
        {
            time = 0;
            cxt.attackCooling = true;
            stateMachine.ChangeState("idle");
        }
    }
}
