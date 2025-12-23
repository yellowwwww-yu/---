using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHurtBox : HurtBox
{
    public override void Awake()
    {
        base.Awake();
    }

    public override void OnHurt(HitData hitData)
    {
        base.OnHurt(hitData);
        Plant.instance.CreatHitEffect(transform.parent,new Vector3(1,3,1));
        Vector2 hitDirection = hitData.hitDirection;
        // ChangeBoolDirection(forceDirection);
        // SquirtBool();
        Plant.instance.CreatBool(transform.parent,hitDirection);
    }

    // private void ChangeBoolDirection(Vector2 hitDirection)
    // {
    //     Vector3 newRotation = boolSystemObj.transform.eulerAngles;
    //     if (boolSystem.IsAlive())
    //     {
    //         return;
    //     }
    //     if (hitDirection.x > 0)
    //     {
    //         newRotation.z = -12;
    //         boolSystemObj.transform.eulerAngles = newRotation;
    //     }
    //     else if (hitDirection.x < 0)
    //     {
    //         newRotation.z = -12+160;
    //         boolSystemObj.transform.eulerAngles = newRotation;
    //     }
    // }

    // private void SquirtBool()
    // {
    //     boolSystem.Play();
    // }
}
