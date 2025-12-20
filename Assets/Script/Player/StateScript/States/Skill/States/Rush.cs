using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class Rush : State
{
    public Rush(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("½øÈëRush");
        playerSM.ChangeAnimation("rush");
        if (cxt.OnFloor)
        {
            Plant.instance.CreatRushSmoke(cxt.transform);
        }
        else
        {
            Plant.instance.CreatAirRushSmoke(cxt.transform);
        }        
        cxt.moveController.canMove = true;
        cxt.moveController.ChangeMoveModule("rush");
        cxt.RB.velocity = Vector2.zero;
        cxt.RB.velocity = new Vector2(cxt.FaceDirection.x*cxt.RushSpeed,cxt.RB.velocity.y);
        float endValue = cxt.RunSpeed/cxt.RushSpeed;
        AnimationCurve curve = AnimationCurve.EaseInOut(0,1,1,endValue);      
        float duration = cxt.RushDuration;
        cxt.curve.CurveValue(
            cxt.RushSpeed,
            duration,
            curve,
            v =>
            {
                Vector2 newVelocity = cxt.RB.velocity;
                newVelocity.x = v*cxt.FaceDirection.x;
                cxt.RB.velocity = newVelocity;
            }
        );
    }
    public override void OnUpdate()
    {    
        base.OnUpdate();
        if (cxt.OnFloor)
        {                
            if(Mathf.Abs(cxt.RB.velocity.x) <= cxt.RunSpeed+0.3 &&InputManager.inistance.run)
            {
                // cxt.curve.StopCurve();
                playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["groundState"].children["run"]);
            }   
            else if (Mathf.Abs(cxt.RB.velocity.x) <= cxt.RunSpeed+0.3 && !InputManager.inistance.run)
            {
                playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["groundState"].children["idle"]);
            }             
        }
        else if (Mathf.Abs(cxt.RB.velocity.x) < 0.1f)
        {
            playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["airState"].children["fall"]);
        }  
    }
    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }
    public override void OnExit()
    {
        Debug.Log("ÍË³öRush");
        // cxt.RB.gravityScale = cxt.GravityScale;
    }
}
