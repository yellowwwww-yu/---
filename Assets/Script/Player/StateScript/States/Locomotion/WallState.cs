using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallState : State
{
    public WallState(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void OnEnter()
    {
        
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
