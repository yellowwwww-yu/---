using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//¥Ê¥¢≥°æ∞–≈œ¢
public class GameManager : MonoBehaviour
{
    public string fromDoor;

    public static GameManager instance;
    
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }

    public void ChangeScene(string fromDoor,string toSceneName)
    {
        this.fromDoor = fromDoor;
        SceneManager.LoadScene(toSceneName);
        PoolManager.instance.ClearPools();
    }
}
