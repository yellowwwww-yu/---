using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtBox : HurtBox
{
    public PlayerContext cxt;
    public BoxCollider2D Collider;

    public override void Awake()
    {
        base.Awake();
        cxt = gameObject.GetComponentInParent<PlayerContext>();
        Collider = GetComponent<BoxCollider2D>();
    }
    public override void OnHurt(HitData hitData)
    {
        base.OnHurt(hitData);
        if (cxt.hurt)
        {
            return;
        }
        cxt.modelControl.TakeDamage(hitData.damage);
        cxt.hurt = true;
        cxt.virtualize = true;
        cxt.moveController.canMove = false;
        cxt.RB.velocity = Vector2.zero;
        Vector2 hitDirection = hitData.hitDirection;
        float knockForce = hitData.knockBack;
        cxt.repulseSystem.ApplayRepulse(cxt.HurtDuration,hitDirection,knockForce);
    }

    public void Disable()
    {
        Collider.enabled = false;
    }

    public void Enable()
    {
        Collider.enabled = true;
    }
}
