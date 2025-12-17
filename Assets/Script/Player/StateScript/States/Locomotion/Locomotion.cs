using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Locomotion : State
{
    public Locomotion(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void SetUp()
    {
        children["groundState"] = new GroundState(cxt,playerSM);
        children["airState"] = new AirState(cxt,playerSM);
        children["wallState"] = new WallState(cxt,playerSM);
    }

    public override void OnEnter()
    {
        cxt.moveController.ChangeMoveModule("normal");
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
        
    }
}
