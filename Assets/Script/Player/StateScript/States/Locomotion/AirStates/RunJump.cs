using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunJump : State
{
    public RunJump(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }
    public override void OnEnter()
    {
        base.OnEnter();
        Debug.Log("½øÈëRunJump");
        Plant.instance.CreatJumpSmoke(cxt.transform);
        cxt.RB.velocity = new Vector2(cxt.RB.velocity.x,cxt.JumpForce);
        playerSM.ChangeAnimation("jumpTree");
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (InputManager.inistance.stopJump&&cxt.RB.velocity.y>0)
        {
            cxt.RB.velocity = new Vector2(cxt.RB.velocity.x,0);
        }
        if(cxt.RB.velocity.y < 0)
        {
            playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["airState"].children["fall"]);
        }
    }

    public override void OnExit()
    {
        base.OnExit();
        Debug.Log("ÍË³öRunJump");
    }
}
