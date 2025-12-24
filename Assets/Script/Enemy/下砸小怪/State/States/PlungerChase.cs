using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerChase : PlungerState
{
    public PlungerChase(PlungerContext cxt, PlungerStateMachine stateMachine) : base(cxt, stateMachine)
    {
    }

    public override void OnEnter()
    {
        cxt.animator.Play("PlungerChase");
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        SetScaleX();
        if (cxt.atAttacRange)
        {
            stateMachine.ChangeState("attack");
        }
    }

    public override void OnFixedUpdate()
    {
        if (cxt.hurt)
        {
            return;
        }
        Vector2 targetPos = (Vector2)cxt.player.position+cxt.chaseOffset;
        Vector2 curPos = cxt.transform.position;
        Vector2 moveDir = (targetPos - curPos).normalized;
        if (Vector2.Distance(curPos, targetPos) > 0.1f)
        {
            cxt.RB.velocity = moveDir*cxt.chaseSpeed;
        }
    }

    private void SetScaleX()
    {
        Vector3 newScale = cxt.transform.localScale;
        float dir = (cxt.player.transform.position - cxt.transform.position).x;
        if (dir != 0)
        {
            newScale.x = Mathf.Sign(dir);
        }        
        cxt.transform.localScale = newScale;
    }
}
