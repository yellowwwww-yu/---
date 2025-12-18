using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyStateMachine : MonoBehaviour
{
    public EnemyState curState;
    public Dictionary<string,EnemyState> states = new Dictionary<string, EnemyState>();

    private void Update()
    {
        curState.OnUpdate();
    }

    private void FixedUpdate()
    {
        curState.OnFixedUpdate();
    }

    public void ChangeState(string newStateName)
    {
        if (curState != null)
        {
            curState.OnExit();
        }
        if (states[newStateName] != null && curState != states[newStateName])
        {
            curState = states[newStateName];
        }
        curState.OnEnter();
    }
}
