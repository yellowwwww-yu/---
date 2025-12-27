using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class AirState : State
{

    public AirState(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void SetUp()
    {
        children["jump"] = new Jump(cxt,playerSM);
        children["fall"] = new Fall(cxt,playerSM);
        children["runJump"] = new RunJump(cxt,playerSM);
    }

    public override void OnEnter()
    {
        cxt.moveController.ChangeMoveModule("air");
    }
    public override void OnUpdate()
    {
        base.OnUpdate();
        if (cxt.OnFloor&&cxt.RB.velocity.y<=0&&!(cxt.curState is Fall))
        {
            Plant.instance.CreatLandSmoke(cxt.transform);
            if (InputManager.inistance.run)
            {
                playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["groundState"].children["run"]);
            }
            else
            {
                playerSM.ChangeState(playerSM.rootState.children["locomotionState"].children["groundState"].children["idle"]);
            }            
        }
        else if (InputManager.inistance.rush)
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
