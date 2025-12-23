using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RepulseSystem : MonoBehaviour
{
    private Rigidbody2D RB;
    private float time = 0;
    private float duration = 0;
    private Vector2 hitDirection;
    private float knockForce;
    private Vector2 startV;
    private Vector2 targetV;
    private AnimationCurve curve;
    [SerializeField]
    private bool applay = false;
    
    private void Awake()
    {
        RB = gameObject.GetComponentInParent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (applay)
        {
            float process = time/duration;
            float rate = curve.Evaluate(process);
            if (hitDirection.y != 0)
            {
                Vector2 newVelocity = RB.velocity;
                newVelocity.y = startV.y*rate;
                RB.velocity = newVelocity;
            }
            else
            {
                Vector2 newVelocity = RB.velocity;
                newVelocity.x = startV.x*rate;
                RB.velocity = newVelocity;
            }
            time += Time.fixedDeltaTime;
            if (time >= duration)
            {
                applay = false;
            }
        }
    }

    public void ApplayRepulse(float duration,Vector2 hitDirection,float knockForce)
    {
        this.duration = duration;
        this.hitDirection = hitDirection;
        this.knockForce = knockForce;

        targetV = RB.velocity;
        startV = RB.velocity + hitDirection*knockForce;
        if (hitDirection.y != 0)
        {
            float start = startV.y;
            float target = targetV.y;
            float endvalue = target/start;
            curve = AnimationCurve.EaseInOut(0,1,1,endvalue);                
        }
        else
        {
            float start = startV.x;
            float target = targetV.x;
            float endvalue = target/start;
            curve = AnimationCurve.EaseInOut(0,1,1,endvalue);
        }

        time = 0;
        applay = true;
    }
}
