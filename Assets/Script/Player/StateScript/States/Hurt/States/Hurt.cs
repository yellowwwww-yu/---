using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Hurt : State
{
    private float time = 0;
    public Hurt(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        cxt.hurt = false;
        time = 0;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (time < cxt.HurtDuration)
        {
            time += Time.deltaTime;
        }
        else
        {
            cxt.moveController.canMove = true;
            playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["groundState"].children["idle"]);
        }
    }
    
}
