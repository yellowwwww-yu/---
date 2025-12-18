using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerStopAttack : PlungerState
{
    private float time;
    private AnimationCurve SpeedCurve = AnimationCurve.EaseInOut(0,1,1,0);
    public PlungerStopAttack(PlungerContext cxt, PlungerStateMachine stateMachine) : base(cxt, stateMachine)
    {
    }

    public override void OnEnter()
    {
        cxt.animator.Play("PlungerStopAttack");
    }

    public override void OnFixedUpdate()
    {
        float process = time/cxt.StopDuration;
        float rate = SpeedCurve.Evaluate(process);
        cxt.RB.velocity *= rate;
        time += Time.fixedDeltaTime;
        if (time > cxt.StopDuration)
        {
            time = 0;
            stateMachine.ChangeState("idle");
        }
    }
}
