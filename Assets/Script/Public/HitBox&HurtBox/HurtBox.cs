using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HurtBox : MonoBehaviour
{
    public SpriteRenderer SP;

    public virtual void Awake()
    {
        SP = gameObject.GetComponentInParent<SpriteRenderer>();
    }
    public virtual void OnHurt(HitData hitData)
    {
        SetSP();
    }



    //…Ë÷√…¡∞◊
    private void SetSP()
    {
        SP.material.SetFloat("_FlashAmount",1);
        StartCoroutine(ResetColor());
    }
    IEnumerator ResetColor()
    {
        yield return new WaitForSeconds(0.25f);
        SP.material.SetFloat("_FlashAmount",0);
    }
}
