using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlungerHurtBox : EnemyHurtBox
{
    [SerializeField]
    private PlungerContext cxt;
    private Collider2D Collider;
    private Vector2 Acceleration = Vector2.zero;
    private float time = 0;

    public override void Awake()
    {
        base.Awake();
        cxt = gameObject.GetComponentInParent<PlungerContext>();
        Collider = GetComponent<Collider2D>();
    }

    public override void OnHurt(HitData hitData)
    {
        base.OnHurt(hitData);        
        cxt.Health -= hitData.damage;
        Vector2 hitDir = hitData.hitDirection;
        float duration = cxt.repulseResetTime;
        float force = hitData.knockBack;
        if (cxt.Health == 0)
        {
            cxt.RB.velocity = Vector2.zero;
            Collider.enabled = false;
        }
        cxt.repulseSystem.ApplayRepulse(duration,hitDir,force);
        time = 0;
        cxt.hurt = true;
    }

    private void FixedUpdate()
    {
        if(cxt.hurt == true)
        {
            time+=Time.fixedDeltaTime;
        }
        if (time >= cxt.repulseResetTime)
        {
            cxt.hurt = false;
        }
    }

}
