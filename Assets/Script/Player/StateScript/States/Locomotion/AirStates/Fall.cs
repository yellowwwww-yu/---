using System.Collections;
using System.Collections.Generic;
using UnityEditor.Advertisements;
using UnityEngine;

public class Fall : State
{
    public Fall(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("½øÈëfall");
        cxt.moveController.ChangeMoveModule("air");
        cxt.animator.Play("fall");
    }
    public override void OnUpdate()
    {
        base.OnUpdate();
    }
    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }
    public override void OnExit()
    {
        Debug.Log("ÍË³öfall");
    }
}
