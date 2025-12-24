using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlungerStateMachine : EnemyStateMachine
{
    public PlungerContext cxt;

    private void Awake()
    {
        cxt = gameObject.GetComponent<PlungerContext>();
    }

    private void Start()
    {
        states["idle"] = new PlungerIdle(cxt,this);
        states["idleWalk"] = new PlungerIdleWalk(cxt,this);
        states["chase"] = new PlungerChase(cxt,this);
        states["attack"] = new PlungerAttack(cxt,this);
        states["stopAttack"] = new PlungerStopAttack(cxt,this);
        states["reBound"] = new PlungerRebound(cxt,this);
        states["death"] = new PlungerDeath(cxt,this);
        ChangeState("idle");
    }
}
