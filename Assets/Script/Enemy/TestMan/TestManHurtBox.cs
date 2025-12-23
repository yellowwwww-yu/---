using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestManHurtBox : EnemyHurtBox
{
    private TestManContext cxt;
    public float knockDuration = 0.2f;

    public override void Awake()
    {
        base.Awake();
        cxt = gameObject.GetComponentInParent<TestManContext>();
    }
    public override void OnHurt(HitData hitData)
    {
        base.OnHurt(hitData);
        // Plant.instance.CreatHitEffect(transform.parent,new Vector3(1,2,1));
        Vector2 forceDirection = hitData.hitDirection;
        // ChangeBoolDirection(forceDirection);
        // SquirtBool();
        ApplayKnock(forceDirection,hitData);
        // SetSP();
    }

    // private void ChangeBoolDirection(Vector2 hitDirection)
    // {
    //     Vector3 newRotation = cxt.boolSystemObj.transform.eulerAngles;
    //     if (cxt.boolSystem.IsAlive())
    //     {
    //         return;
    //     }
    //     if (hitDirection.x > 0)
    //     {
    //         newRotation.z = -12;
    //         cxt.boolSystemObj.transform.eulerAngles = newRotation;
    //     }
    //     else if (hitDirection.x < 0)
    //     {
    //         newRotation.z = -12+160;
    //         cxt.boolSystemObj.transform.eulerAngles = newRotation;
    //     }
    // }

    // private void SquirtBool()
    // {
    //     cxt.boolSystem.Play();
    // }

    private void ApplayKnock(Vector2 forceDirection,HitData hitData)
    {
        Vector2 moveDirection = forceDirection;
        if (forceDirection.y != 0)
        {
            moveDirection.x = cxt.RB.velocity.x;
            cxt.RB.velocity = moveDirection*hitData.knockBack;
        }
        else
        {
            moveDirection.y = cxt.RB.velocity.y;
            cxt.RB.velocity = moveDirection*hitData.knockBack;
            AnimationCurve curve = AnimationCurve.EaseInOut(0,1,1,0);
            cxt.curve.CurveValue(hitData.knockBack, knockDuration, curve, v =>
            {
                float newKnockBack = v;
                cxt.RB.velocity = moveDirection*newKnockBack;
            });
        }
    }

    // private void SetSP()
    // {
    //     cxt.SP.material.SetFloat("_FlashAmount",1);
    //     StartCoroutine(ResetColor());
    // }

    // IEnumerator ResetColor()
    // {
    //     yield return new WaitForSeconds(0.1f);
    //     cxt.SP.material.SetFloat("_FlashAmount",0);
    // }
}
