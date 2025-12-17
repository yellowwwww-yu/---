using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Contral : MonoBehaviour
{
    public GameObject originPrefab;
    public void QueueFree()
    {
        PoolManager.instance.Release(originPrefab,gameObject);
    }
}
