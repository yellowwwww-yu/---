using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCheck : MonoBehaviour
{
    public bool hasPlayer;
    [SerializeField] private PlungerContext cxt;

    private void Awake()
    {
        cxt = gameObject.GetComponentInParent<PlungerContext>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            cxt.player = collision.transform;
            hasPlayer = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            hasPlayer = false;
        }
    }
}
