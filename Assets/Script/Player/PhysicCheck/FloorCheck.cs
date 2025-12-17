using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorCheck : MonoBehaviour
{
    private PlayerContext cxt;

    private void Awake()
    {
        cxt = gameObject.GetComponentInParent<PlayerContext>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        cxt.OnFloor = true;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        cxt.OnFloor = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        cxt.OnFloor = false;
    }
}
