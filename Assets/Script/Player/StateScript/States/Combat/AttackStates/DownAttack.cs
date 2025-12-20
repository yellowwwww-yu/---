using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownAttack : State
{
    private float time = 0;
    public DownAttack(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        cxt.AttackDirection = new Vector2(0,-1);
        // Plant.instance.CreatAttackEffcet(cxt.transform,"down");
        playerSM.ChangeAnimation("downAttack");
    }

    
    public override void OnUpdate()
    {
        base.OnUpdate();
        if (cxt.attackEnd)
        {
            playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["groundState"].children["idle"]);
        }
        // time += Time.deltaTime;
        // if (time > cxt.AttackDuration)
        // {
        //     playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["groundState"].children["idle"]);
        // }
    }

    public override void OnExit()
    {
        base.OnExit();
        time = 0;
        cxt.attackEnd = false;
    }
}
