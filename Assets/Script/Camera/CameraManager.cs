using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField]private GameObject playerFollow;
    [SerializeField]private CinemachineVirtualCamera myCamera;
    [SerializeField]private CinemachineFramingTransposer framing;
    [SerializeField]private GameObject player;
    [SerializeField]private PlayerContext playerCxt;
    [SerializeField]private float playerScaleX = 1;
    [SerializeField]private float SetOffsetXDuration;
    [SerializeField]private float SetYDampingDuration;
    [SerializeField]private float YDamping_Up;
    [SerializeField]private float YDamping_Down;
    [SerializeField]private bool MoveUp = false;
    private Coroutine OffsetCoroutine = null;
    private Coroutine YDampingCoroutine = null;

    public static CameraManager instance;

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

    private void Update()
    {
        if(player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            playerCxt = player.GetComponent<PlayerContext>();
            playerFollow = GameObject.FindGameObjectWithTag("PlayerFollowCamera");
            myCamera = playerFollow.GetComponent<CinemachineVirtualCamera>();
            framing = myCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
            myCamera.Follow = player.transform;
        }
        else
        {
            SetOffsetX();
            SetYDamping();
        }
    }

    private void SetOffsetX()
    {
        if(player.transform.localScale.x != playerScaleX)
        {                
            if(OffsetCoroutine != null)
            {
               StopCoroutine(OffsetCoroutine);
            }
            playerScaleX = player.transform.localScale.x;
            OffsetCoroutine = StartCoroutine(SetOffsetX(playerScaleX));
        }
    }

    IEnumerator SetOffsetX(float targetValue)
    {
        float startValue = framing.m_TrackedObjectOffset.x;
        AnimationCurve curve = AnimationCurve.EaseInOut(0,startValue,SetOffsetXDuration,targetValue);
        float time = 0;
        while (time <= SetOffsetXDuration)
        {
            framing.m_TrackedObjectOffset.x = curve.Evaluate(time);
            time+=Time.deltaTime;
            yield return null;
        }
    }

    private void SetYDamping()
    {
        float velocityY = playerCxt.RB.velocity.y;
        if (velocityY > 0 && !playerCxt.OnFloor)
        {
            MoveUp = true;
            framing.m_YDamping = YDamping_Up;
        }
        else if(velocityY <= 0 && !playerCxt.OnFloor&&MoveUp)
        {
            MoveUp = false;
            if(YDampingCoroutine != null)
            {
                StopCoroutine(YDampingCoroutine);
            }
            YDampingCoroutine = StartCoroutine(SetYDamping(YDamping_Down));
        }
    }

    IEnumerator SetYDamping(float targetValue)
    {
        float startValue = framing.m_YDamping;
        AnimationCurve curve = AnimationCurve.EaseInOut(0,startValue,SetYDampingDuration,targetValue);
        float time = 0;
        while (time <= SetYDampingDuration)
        {
            framing.m_YDamping = curve.Evaluate(time/SetYDampingDuration);
            time += Time.deltaTime;
            yield return null;
        }
    }

    // public GameObject mainCamera;
    // private Camera myCamera;
    // public Vector2 deadZoneSize = new Vector2(2f,1f);
    // public Vector3 velocity = Vector3.zero;
    // public Vector3 offset = new Vector3(0,2,0);
    // public GameObject player;
    // public float size;
    // public float smoothTimeUP = 1.5f;
    // public float smoothTimeDown = 0.2f;
    // public float smoothTimeNomal = 0.2f;
    // public float smoothTimeChangeDuration = 1;
    // public float smoothTimeChangeTime = 0;
    // private float lookTime = 0;
    // public static CameraManager instance;

    // void Awake()
    // {
    //     if (instance == null)
    //     {
    //         instance = this;
    //     }
    //     else
    //     {
    //         Destroy(gameObject);
    //     }
    //     DontDestroyOnLoad(gameObject);        
    // }

    // private void FixedUpdate()
    // {
    //     if(mainCamera == null)
    //     {
    //         mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
    //         myCamera = mainCamera.GetComponent<Camera>();
    //         myCamera.orthographicSize = size;
    //         player = GameObject.FindGameObjectWithTag("Player");
    //     }
    //     Vector3 camPos = mainCamera.transform.position;
    //     offset.x = Mathf.Abs(offset.x)*player.transform.localScale.x;
    //     offset.z = camPos.z;
    //     Vector3 targetPosition = player.transform.position+offset;
    //     camPos = targetPosition;
    //     // Vector3 diff = targetPosition - camPos;

    //     // if (Mathf.Abs(diff.x) > deadZoneSize.x)
    //     // {
    //     //     camPos.x = targetPosition.x - Mathf.Sign(diff.x)*deadZoneSize.x;
    //     //     // camPos.x = Mathf.Round(camPos.x*16)/16;
    //     // }

    //     // if (Mathf.Abs(diff.y) > deadZoneSize.y)
    //     // {
    //     //     camPos.y = targetPosition.y - Mathf.Sign(diff.y)*deadZoneSize.y;
    //     //     // camPos.y = Mathf.Round(camPos.y*16)/16;
    //     // }
    //     float smoothTime = 0;
    //     PlayerContext cxt = player.GetComponent<PlayerContext>();
    //     float playerVelocityY = player.GetComponent<Rigidbody2D>().velocity.y;
    //     if (playerVelocityY <= 0&&!cxt.OnFloor)
    //     {            
    //         float ratio = smoothTimeChangeTime/smoothTimeChangeDuration;
    //         float endvalue = smoothTimeDown/smoothTimeUP;
    //         smoothTime = smoothTimeUP*Mathf.Lerp(1,endvalue,ratio);
    //         smoothTimeChangeTime += Time.fixedDeltaTime;
    //     }
    //     else if(playerVelocityY > 0&&!cxt.OnFloor)
    //     {
    //         smoothTimeChangeTime = 0;
    //         smoothTime = smoothTimeUP;            
    //     }
    //     else if (cxt.OnFloor)
    //     {
    //         smoothTimeChangeTime = 0;
    //         smoothTime = smoothTimeNomal;
    //     }
    //     mainCamera.transform.position = Vector3.SmoothDamp(
    //         mainCamera.transform.position,
    //         new Vector3(camPos.x,camPos.y,camPos.z),
    //         ref velocity,
    //         smoothTime
    //         );

    //     Look();
    // }

    // private void Look()
    // {
    //     Vector3 camPos = mainCamera.transform.position;
    //     Vector3 UpOffset = new Vector3(0,2,0);
    //     Vector3 DownOffset = new Vector3(0,-6,0);
    //     Vector3 targetPos = camPos;
        
    //     PlayerContext cxt = player.GetComponent<PlayerContext>();

    //     if (InputManager.inistance.inputDirection.y != 0&&!InputManager.inistance.attack)
    //     {
    //         lookTime+=Time.deltaTime;
    //     }
    //     else
    //     {
    //         lookTime = 0;
    //     }

    //     if (InputManager.inistance.inputDirection.y > 0)
    //     {
    //         targetPos = camPos + UpOffset;
    //     }
    //     else if (InputManager.inistance.inputDirection.y < 0)
    //     {
    //         targetPos = camPos + DownOffset;
    //     }

    //     if(InputManager.inistance.inputDirection.y != 0&&cxt.OnFloor&&lookTime>1.5f)
    //     {
    //         mainCamera.transform.position = Vector3.SmoothDamp(
    //             mainCamera.transform.position,
    //             targetPos,
    //             ref velocity,
    //             smoothTimeUP
    //         );
    //     }
        
    // }
}
