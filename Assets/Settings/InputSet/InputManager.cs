using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager inistance{get;private set;}
    public InputActionReference jumpAction;
    public InputActionReference attackAction;
    public InputActionReference moveAction;
    public InputActionReference rushAction;
    public bool jump;
    public bool stopJump;
    public bool attack;
    public bool rush;
    public bool run;
    private float attackReadyTime = 0;
    public Vector2 inputDirection{get;private set;}
    private void Awake(){
        if(!inistance){
            inistance = this;
        }
        else{
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        jump = jumpAction.action.WasPressedThisFrame();
        stopJump = jumpAction.action.WasReleasedThisFrame();
        bool attackButton = attackAction.action.WasPressedThisFrame();
        rush = rushAction.action.WasPressedThisFrame();     
        run = rushAction.action.IsPressed();   
        inputDirection = moveAction.action.ReadValue<Vector2>();

        if (attackButton)
        {
            attack = true;
        }
        if (attack)
        {
            attackReadyTime += Time.deltaTime;
        }
        if (attackReadyTime > 0.2)
        {
            attack = false;
            attackReadyTime = 0;
        }
    }
}
