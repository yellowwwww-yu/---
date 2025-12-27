using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    public static PoolManager instance;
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

    private Dictionary<GameObject,IObjectPool<GameObject>> pools = new Dictionary<GameObject, IObjectPool<GameObject>>();

    private IObjectPool<GameObject> CreatPool(GameObject prefab)
    {
        return new ObjectPool<GameObject>(
            createFunc: ()=>
            {
                GameObject obj = Instantiate(prefab);
                obj.GetComponent<Contral>().originPrefab = prefab;
                return obj;
            },
            actionOnGet: obj =>
            {
                obj.SetActive(true);
            },
            actionOnRelease: obj =>
            {
                obj.SetActive(false);
            },
            actionOnDestroy: obj =>
            {
                Destroy(obj);
            },
            true,
            10,
            10000
        );
    }

    public GameObject Get(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
        {
            pools[prefab] = CreatPool(prefab);
        }

        return pools[prefab].Get();
    }

    public void Release(GameObject prefab,GameObject obj)
    {
        pools[prefab].Release(obj);
    }

    public void ClearPools()
    {
        pools.Clear();
    }
}
