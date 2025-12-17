using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : State
{
    public Skill(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void SetUp()
    {
        children["rush"] = new Rush(cxt,playerSM);
    }

    public override void OnEnter()
    {
        cxt.moveController.canMove = false;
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
        cxt.moveController.canMove = true;
    }
}
