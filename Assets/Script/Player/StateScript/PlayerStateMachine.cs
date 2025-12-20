using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

public class PlayerStateMachine : MonoBehaviour
{
    public PlayerContext cxt;
    public State rootState;
    public State curState;
    public string curAnimation = "idle";
    

    private void Awake()
    {
        cxt = gameObject.GetComponent<PlayerContext>();
        rootState = new RootState(cxt,this);
    }
    private void Start()
    {
        rootState.SetUpRecursive();
        rootState.SetParent();        
        curState = rootState.children["locomotionState"].children["groundState"].children["idle"];
    }

    private void Update()
    {
        CheckAnimation();
        curState.OnUpdate();
        cxt.curState = curState;
    }

    private void FixedUpdate()
    {
        curState.OnFixedUpdate();
    }

    private State FindPublicParent(State from,State to)
    {
        HashSet<State> parents = new HashSet<State>();
        for(State parent=from; parent!=null; parent = parent.parentState)
        {
            parents.Add(parent);
        }
        for(State aim = to; aim!=null; aim = aim.parentState)
        {
            if (parents.Contains(aim))
            {
                return aim;
            }
        }
        return null;
    }

    public void ChangeState(State to)
    {
        State from = curState;
        State publicParent = FindPublicParent(from,to);
        for(State state = from; state!=null; state = state.parentState)
        {
            state.OnExit();
        }
        Stack<State> states = new Stack<State>();
        for(State state = to; state != null; state = state.parentState)
        {
            states.Push(state);
        }
        while (states.Count > 0)
        {
            states.Pop().OnEnter();
        }
        curState = to;
    }

    public void ChangeAnimation(string name)
    {
        cxt.animator.Play(name);
        curAnimation = name;
    }

    private void CheckAnimation()
    {
        var curAnimationData = cxt.animator.GetCurrentAnimatorStateInfo(0);
        if (!curAnimationData.IsName(curAnimation))
        {
            cxt.animator.Play(curAnimation);
        }
    }
}
