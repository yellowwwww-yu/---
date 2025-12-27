using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public string myDoorName;
    public Vector3 birthPos;
    [SerializeField]private string toSceneName;
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.CompareTag("Player"))
        {
            GameManager.instance.ChangeScene(myDoorName,toSceneName);
        }
    }
}
