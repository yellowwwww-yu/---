using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoolSystem : MonoBehaviour
{
    public ParticleSystem boolSystem;
    public Contral contral;
    private float time = 0;

    private void Awake()
    {
        boolSystem = gameObject.GetComponent<ParticleSystem>();
        contral = gameObject.GetComponent<Contral>();
    }

    private void OnDisable()
    {
        time = 0;
    }

    private void Update()
    {
        time += Time.deltaTime;
        if (!boolSystem.isPlaying&&time>1)
        {
            contral.QueueFree();
        }
    }
}
