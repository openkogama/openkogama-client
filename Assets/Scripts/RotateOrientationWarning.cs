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
    private float targetRotationTime;
    [SerializeField]
    private float targetPauseTime;
    [SerializeField]
    private float targetFadeTime;
    private Image image;

    public RotateOrientationWarning() { }

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    public void SetAnimationState(bool isAnimating) { }
    private IEnumerator RotationAnimationCoroutine() { return default; }
    private void OnDestroy() { }
}
