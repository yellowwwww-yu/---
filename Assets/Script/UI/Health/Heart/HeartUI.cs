using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartUI : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public void Birth()
    {
        animator.Play("start");
    }
    public void Crushing()
    {
        animator.Play("crushing");
    }
    public void Recovery()
    {
        animator.Play("recovery");
    }

}
