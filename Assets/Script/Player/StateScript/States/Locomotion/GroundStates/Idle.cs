using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Idle : State
{
    public Idle(PlayerContext cxt,PlayerStateMachine playerSM):base(cxt,playerSM)
    {
        
    }
    public override void OnEnter()
    {
        Debug.Log("进入idle");
        // cxt.RB.velocity = Vector2.zero;
        cxt.moveController.ChangeMoveModule("normal");
        playerSM.ChangeAnimation("idle");
    }
    public override void OnUpdate()
    {
        base.OnUpdate();
        if (InputManager.inistance.inputDirection.x != 0)
        {
            playerSM.ChangeState(parentState.children["walk"]);
        }
        else if(cxt.OnFloor&&!InputManager.inistance.rush&&!InputManager.inistance.jump)
        {
            cxt.RB.velocity = Vector2.zero;
        }
    }
    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }
    public override void OnExit()
    {
        Debug.Log("退出idle");
    }
}
