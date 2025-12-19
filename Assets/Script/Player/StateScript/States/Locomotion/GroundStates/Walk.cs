using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Walk : State
{
    public Walk(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("½øÈëwalk");
        cxt.animator.Play("walk");
    }
    public override void OnUpdate()
    {
        base.OnUpdate();
        var curAnimation = cxt.animator.GetCurrentAnimatorStateInfo(0);
        if (!curAnimation.IsName("walk"))
        {
            cxt.animator.Play("walk");
        }
    }
    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
        float moveDirection = cxt.moveController.inputDirX;
        if (moveDirection == 0)
        {
            playerSM.ChangeState(parentState.children["idle"]);
        }
    }
    public override void OnExit()
    {
        Debug.Log("ÍË³öwalk");
    }

}
