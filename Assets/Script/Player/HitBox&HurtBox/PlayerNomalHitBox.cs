using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class PlayerNomalHitBox : HitBox
{
    public PlayerContext cxt;

    private void Awake()
    {
        cxt = gameObject.GetComponentInParent<PlayerContext>();
    }
    private void Update()
    {
        if (!cxt)
        {
            cxt = gameObject.GetComponentInParent<PlayerContext>();
        }
    }
    public override void OnHit()
    {
        base.OnHit();
        if (cxt)
        {
            hitDirection = cxt.AttackDirection;
            cxt.hit = true;
            cxt.modelControl.AddEnergy(cxt.recoverEnergy);
        }        
    }
}
