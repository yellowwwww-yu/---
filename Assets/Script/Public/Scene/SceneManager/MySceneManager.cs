using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class MySceneManager : MonoBehaviour
{    
    [SerializeField]private GameObject playerPrefab;
    [SerializeField]private Dictionary<string,SceneChange> doors = new Dictionary<string, SceneChange>();
    private void Start()
    {
        GameObject playerObj = null;
        if (GameObject.FindWithTag("Player") == null)
        {
            playerObj = Instantiate(playerPrefab);            
        }
        SceneChange[] sceneChanges = GameObject.FindObjectsOfType<SceneChange>();
        foreach(SceneChange i in sceneChanges)
        {
            doors[i.myDoorName] = i;
        }

        if(playerObj != null)
        {
            Debug.Log(GameManager.instance.fromDoor);
            SetBirthPos(GameManager.instance.fromDoor,playerObj.transform);
        }        
    }



    private void SetBirthPos(string fromDoor,Transform player)
    {
        if(fromDoor == "right")
        {
            Debug.Log("RRRRRRRRRR");
            player.position = doors["left"].birthPos;
            player.localScale = new Vector3(1,1,1);
        }
        else if(fromDoor == "left")
        {
            player.position = doors["right"].birthPos;
            player.localScale = new Vector3(-1,1,1);
        }
        else if(fromDoor == "up")
        {
            player.position = doors["down"].birthPos;
        }
        else if(fromDoor == "down")
        {
            player.position = doors["up"].birthPos;
        }
        // GameObject camera = GameObject.FindGameObjectWithTag("MainCamera");
        // Vector3 offset = CameraManager.instance.offset;
        // offset.z = camera.transform.position.z;
        // camera.transform.position = player.position+offset;
    }
}
