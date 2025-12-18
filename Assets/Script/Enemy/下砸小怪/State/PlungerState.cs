using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerState : EnemyState
{
    public PlungerContext cxt;
    public PlungerStateMachine stateMachine;
    public PlungerState(PlungerContext cxt,PlungerStateMachine stateMachine)
    {
        this.cxt = cxt;
        this.stateMachine = stateMachine;
    }
}
