using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestManContext : MonoBehaviour
{
    public Rigidbody2D RB;
    public Curve curve;
    public SpriteRenderer SP;

    private void Awake()
    {
        RB = gameObject.GetComponent<Rigidbody2D>();
        curve = gameObject.GetComponent<Curve>();
        SP = gameObject.GetComponent<SpriteRenderer>();
    }
}
