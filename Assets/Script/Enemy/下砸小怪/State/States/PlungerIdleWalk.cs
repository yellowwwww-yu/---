using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerIdleWalk : PlungerState
{
    [SerializeField]
    private Vector2 startPos;
    private Vector2 targetPos;
    private float walkTime = 0;
    public PlungerIdleWalk(PlungerContext cxt, PlungerStateMachine stateMachine) : base(cxt, stateMachine)
    {
    }

    public override void OnEnter()
    {
        startPos = (Vector2)cxt.transform.position;
        targetPos = startPos;
        walkTime = 0;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        SetScaleX();
        if (cxt.findPlayer)
        {
            stateMachine.ChangeState("chase");
        }
    }

    public override void OnFixedUpdate()
    {
        Vector2 curPos = cxt.transform.position;
        if (Vector2.Distance(curPos, targetPos) > 0.1f&&walkTime<cxt.idleWalkMaxTime)
        {
            walkTime += Time.fixedDeltaTime;
            Vector2 dir = (targetPos-curPos).normalized;
            cxt.RB.velocity = dir*cxt.idleWalkSpeed;
        }
        else
        {
            walkTime = 0;
            targetPos = startPos + Random.insideUnitCircle*cxt.idleWalkRangeRadius;
        }
    }

    private void SetScaleX()
    {
        Vector3 newScale = cxt.transform.localScale;
        float velocityX = Mathf.Sign(cxt.RB.velocity.x);
        if (Mathf.Abs(velocityX) > 0.1)
        {
            newScale.x = velocityX;
        }        
        cxt.transform.localScale = newScale;
    }
}
