using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orthographic3DObjectUIScaling : MonoBehaviour
{
    [SerializeField]
    private Vector2 baseInchThresholds = new Vector2(5f, 3f);
    [SerializeField]
    private bool isScalingWithX = true;
    [SerializeField]
    private bool isScalingWithY = true;
    private float storedDPI;
    private Vector3 originalScale;
    private Vector2 storedScreen;

    public Orthographic3DObjectUIScaling() { }

    private void Awake()
    {
        storedDPI = 0f;
        originalScale = transform.localScale;
        storedScreen = Vector2.zero;
        StartCoroutine(SetObjectScaleCoroutine());
    }

    private IEnumerator SetObjectScaleCoroutine()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            float dpi = ((Screen.dpi > 0f) ? Screen.dpi : 100f);
            Vector2 screen = new Vector2(Screen.width, Screen.height);
            if (dpi != storedDPI || screen.x != storedScreen.x || screen.y != storedScreen.y)
            {
                storedDPI = dpi;
                storedScreen = screen;
                SetObjectScale(dpi, screen);
            }
        }
    }

    private void SetObjectScale(float dpi, Vector2 screen)
    {
        float num = (MVGameControllerBase.WebPlayAsTouch ? 1.5f : 1f);
        if (ScreenSizeOptimizer.IsInHalfResolution && !MVGameControllerBase.WebPlayAsTouch)
        {
            dpi *= 0.5f;
        }
        float num2 = screen.x / dpi;
        float num3 = screen.y / dpi;
        float num4 = num * baseInchThresholds.x;
        float num5 = num * baseInchThresholds.y;
        float num6 = 1f;
        float num7 = 1f;
        if (isScalingWithX && num2 < num4)
        {
            num6 = num2 / num4;
        }
        if (isScalingWithY && num3 > num5)
        {
            num7 = num5 / num3;
        }
        transform.localScale = originalScale * (num7 * num6 * num);
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
