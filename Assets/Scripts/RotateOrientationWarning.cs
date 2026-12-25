using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class RotateOrientationWarning : MonoBehaviour
{
    [Range(0f, 360f)]
    [SerializeField]
    private float startRotationAngle;
    [Range(0f, 360f)]
    [SerializeField]
    private float targetRotationAngle;
    [SerializeField]
    private float targetRotationTime = 1f;
    [SerializeField]
    private float targetPauseTime = 0.4f;
    [SerializeField]
    private float targetFadeTime = 0.2f;
    private Image image;

    public RotateOrientationWarning() { }

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    public void SetAnimationState(bool isAnimating)
    {
        if (isAnimating)
        {
            StartCoroutine(RotationAnimationCoroutine());
        }
        else
        {
            StopAllCoroutines();
        }
    }

    private IEnumerator RotationAnimationCoroutine()
    {
        while (true)
        {
            float rotationTime = 0f;
            while (rotationTime <= targetRotationTime)
            {
                rotationTime += Time.deltaTime;
                float t = MathFunctions.SmoothInverseLerp(0f, targetRotationTime, rotationTime);
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(startRotationAngle, targetRotationAngle, t));
                yield return null;
            }
            yield return new WaitForSeconds(targetPauseTime);
            float fadeTime = 0f;
            while (fadeTime <= targetFadeTime)
            {
                fadeTime += Time.deltaTime;
                float a = Mathf.Lerp(1f, 0f, MathFunctions.SmoothInverseLerp(0f, targetFadeTime, fadeTime));
                image.color = new Color(image.color.r, image.color.g, image.color.b, a);
                yield return null;
            }
            transform.rotation = Quaternion.Euler(0f, 0f, startRotationAngle);
            fadeTime = 0f;
            while (fadeTime <= targetFadeTime)
            {
                fadeTime += Time.deltaTime;
                float a2 = Mathf.Lerp(0f, 1f, MathFunctions.SmoothInverseLerp(0f, targetFadeTime, fadeTime));
                image.color = new Color(image.color.r, image.color.g, image.color.b, a2);
                yield return null;
            }
            yield return new WaitForSeconds(targetPauseTime * 0.5f);
        }
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
