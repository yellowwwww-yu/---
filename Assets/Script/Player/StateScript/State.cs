using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class State
{
    public State parentState;
    public Dictionary<string,State> children = new Dictionary<string, State>();
    public PlayerContext cxt;
    public PlayerStateMachine playerSM;
    public State(PlayerContext cxt,PlayerStateMachine playerSM)
    {
        this.cxt = cxt;
        this.playerSM = playerSM;
    }

    public virtual void SetUp()
    {
        
    }

    public void SetUpRecursive()
    {
        SetUp();
        foreach(State child in children.Values)
        {
            child.SetUpRecursive();
        }
    }

    public void SetParent()
    {
        foreach(State child in children.Values)
        {
            child.parentState = this;
            child.SetParent();
        }
    }

    public virtual void OnEnter()
    {
        
    }
    public virtual void OnUpdate()
    {
        parentState?.OnUpdate();
    }
    public virtual void OnFixedUpdate()
    {
        parentState?.OnFixedUpdate();
    }
    public virtual void OnExit()
    {
        
    }
}
