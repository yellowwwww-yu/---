using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Run : State
{
    private bool slowDown = false;
    private bool turnAround = false;
    public Run(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("½øÈërun");
        cxt.moveController.ChangeMoveModule("run");
        cxt.animator.Play("run");
    }
    public override void OnUpdate()
    {
        base.OnUpdate();
    }
    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();

        float moveDirection = cxt.moveController.inputDirX;
        slowDown = cxt.moveController.slowDown;
        turnAround = cxt.moveController.turnAround;
        if (!InputManager.inistance.run&&Mathf.Abs(cxt.RB.velocity.x)<0.1&&!slowDown&&!turnAround)
        {
            playerSM.ChangeState(parentState.children["idle"]);
        }
        // else if (moveDirection!=0&&!InputManager.inistance.run&&!slowDown&&!turnAround)
        // {
        //     playerSM.ChangeState(parentState.children["walk"]);
        // }
    }
    public override void OnExit()
    {
        Debug.Log("ÍË³örun");
    }
}
