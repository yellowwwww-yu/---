using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plant : MonoBehaviour
{
    public GameObject DaoGuangPrefab;
    public GameObject HitEffect;
    public GameObject JumpSmoke;
    public GameObject DoubleJumpSmoke;
    public GameObject RushSmoke;
    public GameObject AirRushSmoke;
    public GameObject LandSmoke;
    public GameObject NormalAttack;
    public GameObject UpAttack;
    public GameObject DownAttack;
    public GameObject ComboAttack;
    public GameObject BoolSysetem;
    public static Plant instance;
    private void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }



    public void CreatHitEffect(Transform parent,Vector3 scale)
    {
        GameObject hitEffect = PoolManager.instance.Get(HitEffect);
        hitEffect.transform.SetParent(parent);
        hitEffect.transform.localPosition = new Vector3(0,0,0);
        hitEffect.transform.localScale = scale;
        float z = UnityEngine.Random.Range(-360f,360f);
        hitEffect.transform.eulerAngles = new Vector3(0,0,z);
    }

    public void CreatJumpSmoke(Transform parent)
    {
        GameObject jumpSmoke = PoolManager.instance.Get(JumpSmoke);
        Vector3 offset = new Vector3(0,-1.5f,0);
        jumpSmoke.transform.position = parent.transform.position+offset;
    }

    public void CreatDoubleJumpSmoke(Transform parent)
    {
        GameObject doubleJumpSmoke = PoolManager.instance.Get(DoubleJumpSmoke);
        Vector3 offset = new Vector3(0,-0.7f,0);
        doubleJumpSmoke.transform.position = parent.transform.position+offset;
    }

    public void CreatRushSmoke(Transform parent)
    {
        GameObject rushSmoke = PoolManager.instance.Get(RushSmoke);
        float direction = parent.localScale.x;
        Vector3 offset = new Vector3(-0.5f*direction,-1.26f,0);
        rushSmoke.transform.position = parent.transform.position+offset;
        rushSmoke.transform.localScale = parent.transform.localScale;
    }

    public void CreatAirRushSmoke(Transform parent)
    {
        GameObject rushSmoke = PoolManager.instance.Get(AirRushSmoke);
        float direction = parent.localScale.x;
        Vector3 offset = new Vector3(-0.5f*direction,0,0);
        rushSmoke.transform.position = parent.transform.position+offset;
        rushSmoke.transform.localScale = parent.transform.localScale;
    }

    public void CreatLandSmoke(Transform parent)
    {
        GameObject landSmoke = PoolManager.instance.Get(LandSmoke);
        Vector3 offset = new Vector3(0,-2f,0);
        landSmoke.transform.position = parent.transform.position+offset;
    }

    public void CreatAttackEffcet(Transform parent,string type)
    {
        if (type == "normal")
        {
            GameObject normalAttack = PoolManager.instance.Get(NormalAttack);
            normalAttack.transform.SetParent(parent);
            normalAttack.transform.localPosition = new Vector3(0,-0.28f,0);
            normalAttack.transform.localScale = new Vector3(1,1,1);
            Collider2D collider = normalAttack.GetComponent<Collider2D>();
            collider.enabled = true;
        }
        else if(type == "combo")
        {
            GameObject comboAttack = PoolManager.instance.Get(ComboAttack);
            comboAttack.transform.SetParent(parent);
            comboAttack.transform.localPosition = new Vector3(0,-0.28f,0);
            comboAttack.transform.localScale = new Vector3(1,1,1);
            Collider2D collider = comboAttack.GetComponent<Collider2D>();
            collider.enabled = true;
        }
        else if (type == "up")
        {
            GameObject upAttack = PoolManager.instance.Get(UpAttack);
            upAttack.transform.SetParent(parent);
            upAttack.transform.localPosition = new Vector3(0,0,0);
            upAttack.transform.localScale = new Vector3(1,1,1);
            Collider2D collider = upAttack.GetComponent<Collider2D>();
            collider.enabled = true;
        }
        else if(type == "down")
        {
            GameObject downAttack = PoolManager.instance.Get(DownAttack);
            downAttack.transform.SetParent(parent);
            downAttack.transform.localPosition = new Vector3(0,0,0);
            downAttack.transform.localScale = new Vector3(1,1,1);
            Collider2D collider = downAttack.GetComponent<Collider2D>();
            collider.enabled = true;
        }
    }

    public void CreatBool(Transform parent,Vector2 hitDirection)
    {
        GameObject boolSystem = PoolManager.instance.Get(BoolSysetem);
        boolSystem.transform.position = parent.position;
        Vector3 newRotation = boolSystem.transform.eulerAngles;
        if (hitDirection.x > 0)
        {
            newRotation.z = -12;
            boolSystem.transform.eulerAngles = newRotation;
        }
        else if (hitDirection.x < 0)
        {
            newRotation.z = -12+160;
            boolSystem.transform.eulerAngles = newRotation;
        }
        boolSystem.GetComponent<ParticleSystem>().Play();
    }
}
