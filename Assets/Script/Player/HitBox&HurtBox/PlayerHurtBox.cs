using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtBox : HurtBox
{
    public PlayerContext cxt;

    public override void Awake()
    {
        base.Awake();
        cxt = gameObject.GetComponentInParent<PlayerContext>();
    }
    public override void OnHurt(HitData hitData)
    {
        base.OnHurt(hitData);
        cxt.hurt = true;
        Debug.Log("hurt");
    }
}
