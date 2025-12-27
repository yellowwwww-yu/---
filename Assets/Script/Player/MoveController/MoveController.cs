using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;

public class MoveController : MonoBehaviour
{
    public PlayerContext cxt;
    public float inputDirX;
    public string curMoveModule = "normal";
    private float time = 0;
    public float recoilTime = 0.12f;
    public bool slowDown = false;
    public bool turnAround = false;
    public bool canMove = true;
    public float runDirection = 1;

    private void Awake()
    {
        cxt = gameObject.GetComponent<PlayerContext>();
    }

    private void Start()
    {
        ChangeMoveModule("normal");
    }


    private void FixedUpdate()
    {
        if (!canMove)
        {
            return;
        }
        if (cxt.hit)
        {
            ApplyRecoil();
        }
        inputDirX = getMoveDirectionX();
        if (cxt.curState != null)
        {
            if((cxt.curState is NormalAttack||cxt.curState is ComboAttack)&&inputDirX!=0)
            {
                return;
            }
        }        
        switch (curMoveModule)
        {
            case "normal":
                NormalMove();
                break;
            case "run":
                RunMove();
                break;
            case "air":
                AirMove();
                break;
            // case "recoil":
            //     ApplyRecoil();
            //     break;
        }
    }

    public void ChangeMoveModule(string module)
    {
        canMove = true;
        curMoveModule = module;
        time = 0;
        if (module == "run")
        {
            runDirection = cxt.transform.localScale.x;
        }
    }


    private float getMoveDirectionX()
    {
        float moveDirection = InputManager.inistance.inputDirection.x;
        if (moveDirection != 0)
        {
            moveDirection = moveDirection>0?1:-1;
        }
        return moveDirection;
    }

    private void Move(float moveDirection,float speed)
    {        
        cxt.RB.velocity = new Vector2(moveDirection*speed,cxt.RB.velocity.y);
        float faceDirection;
        if (moveDirection != 0)
        {
            faceDirection = moveDirection;
            cxt.transform.localScale = new Vector3(faceDirection,1,1);
        }
    }

    private void NormalMove()
    {
        Move(inputDirX,cxt.WalkSpeed);
    }

    private void AirMove()
    {
        float SpeedX = Mathf.Abs(cxt.RB.velocity.x);
        if (SpeedX > cxt.WalkSpeed+5)
        {
            float duration = 2f;
            float endValue = cxt.WalkSpeed/cxt.RunSpeed;
            AnimationCurve animationCurve = AnimationCurve.EaseInOut(0,1,1,endValue);
            if (time < duration)
            {
                float process = time/duration;
                SpeedX = cxt.RunSpeed*animationCurve.Evaluate(process);
            }
        }
        else
        {
            SpeedX = cxt.WalkSpeed;
            time = 0;
        }

        if (SpeedX > cxt.WalkSpeed)
        {
            RunJumpMove(SpeedX);
        }
        else
        {
            Move(inputDirX,SpeedX);
        }        
    }

    private void RunJumpMove(float SpeedX)
    {
        float moveDirection = cxt.FaceDirection.x;
        cxt.RB.velocity = new Vector2(moveDirection*SpeedX,cxt.RB.velocity.y);
    }

    private void RunMove()
    {        
        if (!InputManager.inistance.run)
        {
            ChangeMoveModule("normal");
        }
        float curDirection = cxt.RB.velocity.x;
        if (curDirection == 0)
        {
            curDirection = cxt.FaceDirection.x;
        }
        
        if (inputDirX * runDirection < 0&&!turnAround)
        {
            runDirection *= -1;
        }
        if (curDirection != 0)
        {
            curDirection = curDirection>0?1:-1;
            cxt.transform.localScale = new Vector3(curDirection,1,1);
            if (curDirection == runDirection&&Mathf.Abs(cxt.RB.velocity.x)>cxt.RunSpeed-0.1f)//前进
            {
                // Debug.Log("RUN");
                turnAround = false;
                cxt.RB.velocity = new Vector2(runDirection*cxt.RunSpeed,cxt.RB.velocity.y);
            }
            else if(curDirection == -runDirection&&!turnAround)//转向
            {
                Debug.Log("TurnAround");
                turnAround = true;
                float duration = 0.6f;
                AnimationCurve curve = AnimationCurve.EaseInOut(0,1,1,-1);
                cxt.curve.CurveValue(cxt.RB.velocity.x, duration, curve, v =>
                {
                    Vector2 newVelocity = cxt.RB.velocity;
                    newVelocity.x = v;
                    cxt.RB.velocity = newVelocity;
                });
            }
        }
        // if (Mathf.Abs(cxt.RB.velocity.x) > 0.1&&!slowDown&&inputDirX==0)//减速
        // {
        //     slowDown = true;
        //     float duration = 0.7f;
        //     AnimationCurve curve = AnimationCurve.EaseInOut(0,1,1,0);
        //     cxt.curve.CurveValue(cxt.RB.velocity.x, duration, curve, v =>
        //     {
        //         Vector2 newVelocity = cxt.RB.velocity;
        //         newVelocity.x = v;
        //         cxt.RB.velocity = newVelocity;
        //     });
        // }
    }

    private void ApplyRecoil()
    {
        Vector2 newVelocity = cxt.RB.velocity;
        if (cxt.AttackDirection.y > 0)
        {
            newVelocity.y -= cxt.UpAttackRecoil;
            cxt.RB.velocity = newVelocity;
            cxt.hit = false;
        }
        else if (cxt.AttackDirection.y < 0)
        {
            newVelocity.y = cxt.DownAttackRecoil;
            cxt.RB.velocity = newVelocity;
            cxt.hit = false;
        }
        else
        {
            canMove = false;
            cxt.hit = false;
            StartCoroutine(resetCanMove());
            float direction = -cxt.AttackDirection.x;
            newVelocity.x = direction*cxt.NormalAttackRecoil;
            AnimationCurve curve = AnimationCurve.EaseInOut(0,1,1,0);
            cxt.curve.CurveValue(newVelocity.x, recoilTime, curve, v =>
            {
                Vector2 velocity = cxt.RB.velocity;
                velocity.x = v;
                cxt.RB.velocity = velocity;
            });
        }
    }

    IEnumerator resetCanMove()
    {
        yield return new WaitForSeconds(0.3f);
        canMove = true;
    }
}
