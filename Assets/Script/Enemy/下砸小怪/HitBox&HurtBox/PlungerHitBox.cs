using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerHitBox : HitBox
{

    public override void OnHit()
    {
        base.OnHit();
        float hitDirX = Mathf.Sign(hurtBox.transform.position.x - transform.position.x);
        if (hitDirX == 0)
        {
            hitDirX = transform.localScale.x;
        }
        hitDirection = new Vector2(hitDirX,0);
    }
}
