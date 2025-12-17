using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundState : State
{
    public GroundState(PlayerContext cxt,PlayerStateMachine playerSM):base(cxt,playerSM)
    {
    }
    public override void SetUp()
    {
        children["idle"] = new Idle(cxt,playerSM);
        children["walk"] = new Walk(cxt,playerSM);
        children["run"] = new Run(cxt,playerSM);
    }
    public override void OnEnter()
    {
        
    }
    public override void OnUpdate()
    {
        base.OnUpdate();
        if (Mathf.Abs(cxt.RB.velocity.x) < 0.1)
        {
            cxt.RB.velocity = new Vector2(0,cxt.RB.velocity.y);
        }
        if (InputManager.inistance.jump&&cxt.OnFloor)
        {
            if(cxt.curState is Run)
            {
                playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["airState"].children["runJump"]);
            }
            else
            {
                playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["airState"].children["jump"]);
            }
        }
        else if (!cxt.OnFloor && cxt.RB.velocity.y < 0)
        {
            playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["airState"].children["fall"]);
        }
        else if (InputManager.inistance.rush && cxt.OnFloor)
        {
            playerSM.ChangeState(playerSM.rootState.children["skillState"].children["rush"]);
        }
        else if (InputManager.inistance.attack&&!cxt.attackCooling)
        {
            if (InputManager.inistance.inputDirection.y > 0)
            {
                playerSM.ChangeState(playerSM.rootState.children["combatState"].children["upAttack"]);
            }
            else if(InputManager.inistance.inputDirection.y < 0&&!cxt.OnFloor)
            {
                playerSM.ChangeState(playerSM.rootState.children["combatState"].children["downAttack"]);
            }
            else
            {
                if (cxt.combo)
                {
                    playerSM.ChangeState(playerSM.rootState.children["combatState"].children["comboAttack"]);
                }
                else
                {
                    playerSM.ChangeState(playerSM.rootState.children["combatState"].children["normalAttack"]);
                }
            }
        }
    }
    public override void OnFixedUpdate()
    {
        base.OnFixedUpdate();
    }
    public override void OnExit()
    {
    }
}
