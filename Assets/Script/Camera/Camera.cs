using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera : MonoBehaviour
{
    public Vector2 deadZoneSize = new Vector2(2f,1f);
    public Vector3 velocity = Vector3.zero;
    public Vector3 offset = new Vector3(0,2,0);
    public GameObject player;
    public float smoothTime = 1.5f;
    private float lookTime = 0;

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void FixedUpdate()
    {
        Vector3 camPos = transform.position;
        Vector3 targetPosition = player.transform.position+offset;
        Vector3 diff = targetPosition - camPos;

        if (Mathf.Abs(diff.x) > deadZoneSize.x)
        {
            camPos.x = targetPosition.x - Mathf.Sign(diff.x)*deadZoneSize.x;
            // camPos.x = Mathf.Round(camPos.x*16)/16;
        }

        if (Mathf.Abs(diff.y) > deadZoneSize.y)
        {
            camPos.y = targetPosition.y - Mathf.Sign(diff.y)*deadZoneSize.y;
            // camPos.y = Mathf.Round(camPos.y*16)/16;
        }

        transform.position = Vector3.SmoothDamp(
            transform.position,
            new Vector3(camPos.x,camPos.y,camPos.z),
            ref velocity,
            smoothTime
            );

        Look();
    }

    private void Look()
    {
        Vector3 camPos = transform.position;
        Vector3 UpOffset = new Vector3(0,2,0);
        Vector3 DownOffset = new Vector3(0,-6,0);
        Vector3 targetPos = camPos;
        
        PlayerContext cxt = player.GetComponent<PlayerContext>();

        if (InputManager.inistance.inputDirection.y != 0&&!InputManager.inistance.attack)
        {
            lookTime+=Time.deltaTime;
        }
        else
        {
            lookTime = 0;
        }

        if (InputManager.inistance.inputDirection.y > 0)
        {
            targetPos = camPos + UpOffset;
        }
        else if (InputManager.inistance.inputDirection.y < 0)
        {
            targetPos = camPos + DownOffset;
        }

        if(InputManager.inistance.inputDirection.y != 0&&cxt.OnFloor&&lookTime>1.5f)
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                targetPos,
                ref velocity,
                smoothTime
            );
        }
        
    }
}
