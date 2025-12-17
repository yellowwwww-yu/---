using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtBox : HurtBox
{
    public PlayerContext cxt;

    public void Awake()
    {
        cxt = gameObject.GetComponent<PlayerContext>();
    }
    public override void OnHurt(HitData hitData)
    {
        base.OnHurt(hitData);
        cxt.hurt = true;
    }
}
