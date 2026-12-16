using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class GameMeterShake : MonoBehaviour
{
    private RectTransform rectTransform;
    private Vector2 startPos;
    private IEnumerator shakeCoroutine;

    public GameMeterShake() { }

    private void Awake()
    {
        rectTransform = transform as RectTransform;
        startPos = rectTransform.anchoredPosition;
    }

    public void StartShake()
    {
        if (shakeCoroutine != null)
        {
            Coroutines.Stop(shakeCoroutine);
        }
        shakeCoroutine = ShakeAnimation();
        Coroutines.Start(shakeCoroutine);
    }

    private IEnumerator ShakeAnimation()
    {
        float shakeTime = 0f;
        while (shakeTime < 0.5f)
        {
            float num = MathFunctions.SmoothInverseLerp(0f, 0.5f, shakeTime);
            rectTransform.anchoredPosition = new Vector2(startPos.x + UnityEngine.Random.Range(-10f, 10f) * (1f - num), startPos.y + UnityEngine.Random.Range(-10f, 10f) * (1f - num));
            shakeTime += Time.deltaTime;
            yield return null;
        }
        rectTransform.anchoredPosition = startPos;
        shakeCoroutine = null;
    }

    private void OnDisable()
    {
        if (shakeCoroutine != null)
        {
            Coroutines.Stop(shakeCoroutine);
        }
    }
}
