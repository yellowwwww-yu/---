using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnergyUI : MonoBehaviour
{
    [SerializeField]private RectTransform fill;
    [SerializeField]private Image eyes;
    public float openEyesDuration;
    public float closeEyesDuration;
    public float fillMoveDuration;

    public void SetFillPos(float newPosY)
    {
        StopCoroutine(setFillPos(newPosY));
        StartCoroutine(setFillPos(newPosY));
    }

    public void OpenEyes()
    {
        StopCoroutine(closeEyes());
        StartCoroutine(openEyes());
    }

    public void CloseEyes()
    {
        StopCoroutine(openEyes());
        StartCoroutine(closeEyes());
    }

    IEnumerator setFillPos(float newPosY)
    {
        float time = 0;
        float curPosY = fill.localPosition.y;
        float count = newPosY - curPosY;
        while (time < fillMoveDuration)
        {
            Vector3 newPos = fill.localPosition;
            float ratio = Mathf.Lerp(0,1,time/fillMoveDuration);
            newPos.y = curPosY + count*ratio;
            fill.localPosition = newPos;
            time += Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator openEyes()
    {
        if (eyes.color.a > 0)
        {
            yield break;
        }
        float time = 0;
        Color newColor = eyes.color;
        while (time < openEyesDuration)
        {            
            newColor.a = Mathf.Lerp(0,1,time/openEyesDuration);
            eyes.color = newColor;
            time += Time.deltaTime;
            yield return null;
        }
    }

    IEnumerator closeEyes()
    {
        if (eyes.color.a < 1)
        {
            yield break;
        }
        float time = 0;
        Color newColor = eyes.color;
        while (time < closeEyesDuration)
        {
            newColor.a = Mathf.Lerp(1,0,time/closeEyesDuration);
            eyes.color = newColor;
            time += Time.deltaTime;
            yield return null;
        }
    }
}
