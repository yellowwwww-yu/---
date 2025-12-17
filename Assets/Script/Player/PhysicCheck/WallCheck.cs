using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallCheck : MonoBehaviour
{
    private PlayerContext cxt;

    private void Awake()
    {
        cxt = gameObject.GetComponentInParent<PlayerContext>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        cxt.OnWall = true;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        cxt.OnWall = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        cxt.OnWall = false;
    }
}
