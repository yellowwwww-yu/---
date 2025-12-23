using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HitBox : MonoBehaviour
{
    public float damage;
    public Vector2 hitDirection;
    public float knockBack;
    public HurtBox hurtBox;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        hurtBox = collision.GetComponent<HurtBox>();
        OnHit();
        if (hurtBox)
        {
            HitData hitData = new HitData(damage,hitDirection,knockBack);
            hurtBox.OnHurt(hitData);
        }
    }

    public virtual void OnHit()
    {
        
    }
}
