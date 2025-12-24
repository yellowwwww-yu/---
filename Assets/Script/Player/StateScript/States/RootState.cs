using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RootState : State
{
    public RootState(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void SetUp()
    {
        children["locomotionState"] = new Locomotion(cxt,playerSM);
        children["combatState"] = new Combat(cxt,playerSM);
        children["skillState"] = new Skill(cxt,playerSM);
        children["hurtState"] = new Hurts(cxt,playerSM);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (cxt.hurt)
        {
            playerSM.ChangeState(children["hurtState"].children["hurt"]);
        }
    }
}
