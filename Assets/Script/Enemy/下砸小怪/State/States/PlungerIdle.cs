using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerIdle : PlungerState
{
    private float time;
    public PlungerIdle(PlungerContext cxt, PlungerStateMachine stateMachine) : base(cxt, stateMachine)
    {
    }

    public override void OnEnter()
    {
        cxt.animator.Play("PlungerIdle");
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (!cxt.findPlayer && !cxt.attackCooling)
        {
            stateMachine.ChangeState("idleWalk");
        }
        else if (cxt.findPlayer && !cxt.attackCooling)
        {
            stateMachine.ChangeState("chase");
        }

        if (cxt.attackCooling)
        {
            time += Time.deltaTime;
        }
        if (time > cxt.attackCoolingTime)
        {
            cxt.attackCooling = false;
        }
    }
}
