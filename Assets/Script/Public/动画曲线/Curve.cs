using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Curve : MonoBehaviour
    {
        private Coroutine coroutine;
        //StartValue为要修改的值的起始值，duration为需要多久完成，curve为动画曲线，最后一个参数为具体的赋值方法，用lambda表达式实现
        public void CurveValue(float StartValue, float duration ,AnimationCurve curve, System.Action<float> SetValueFunc)
        {
            coroutine = StartCoroutine(ChangeValue(StartValue,duration,curve,SetValueFunc));
        }

        public void StopCurve()
        {
            StopCoroutine(coroutine);
        }
        IEnumerator ChangeValue(float value, float duration ,AnimationCurve cure, System.Action<float> SetValue)
        {
            float time = 0f;
            float startValue = value;
            while (time < duration)
            {
                float process = time/duration;
                value = startValue*cure.Evaluate(process);
                SetValue(value);
                time += Time.deltaTime;
                yield return new WaitForFixedUpdate();
            }
        }
    }

