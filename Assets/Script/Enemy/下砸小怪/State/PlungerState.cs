using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PlungerState : EnemyState
{
    public PlungerContext cxt;
    public PlungerStateMachine stateMachine;
    public PlungerState(PlungerContext cxt,PlungerStateMachine stateMachine)
    {
        this.cxt = cxt;
        this.stateMachine = stateMachine;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        if (cxt.Health == 0)
        {
            stateMachine.ChangeState("death");
        }
    }
}
