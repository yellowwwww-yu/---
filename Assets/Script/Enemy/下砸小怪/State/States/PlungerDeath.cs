using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerDeath : PlungerState
{
    public PlungerDeath(PlungerContext cxt, PlungerStateMachine stateMachine) : base(cxt, stateMachine)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        cxt.animator.Play("PlungerDeath");
        cxt.RB.gravityScale = 2;
    }
}
