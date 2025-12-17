using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destroy : Contral
{
    private void Start()
    {
        StartCoroutine(destroy());
    }

    IEnumerator destroy()
    {
        yield return new WaitForSeconds(0.2f);
        QueueFree();
    }
}
