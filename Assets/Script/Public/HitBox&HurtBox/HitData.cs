using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitData
{
    public float damage;
    public Vector2 hitDirection;
    public float knockBack;
    public HitData(float damage,Vector2 hitDirection,float knockBack)
    {
        this.damage = damage;
        this.hitDirection = hitDirection;
        this.knockBack = knockBack;
    }
}
