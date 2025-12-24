using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hurts : State
{
    public Hurts(PlayerContext cxt, PlayerStateMachine playerSM) : base(cxt, playerSM)
    {
    }

    public override void SetUp()
    {
        base.SetUp();
        children["hurt"] = new Hurt(cxt,playerSM);
        
    }
}
