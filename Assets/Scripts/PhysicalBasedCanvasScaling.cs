using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(CanvasScaler))]
public class PhysicalBasedCanvasScaling : MonoBehaviour
{
    public static Action OnScreenDimentionsChanged;
    [Range(1f, 1000f)]
    [SerializeField]
    private float baselineDPI = 400f;
    [SerializeField]
    private Vector2 baseInchThresholds = new Vector2(5f, 3f);
    private const float TouchScale = 1.35f;
    private float storedDPI;
    private Vector2 storedScreen;

    public PhysicalBasedCanvasScaling() { }

    private void Awake()
    {
        storedDPI = 0f;
        storedScreen = Vector2.zero;
        StartCoroutine(SetCanvasScaleCoroutine());
    }

    private IEnumerator SetCanvasScaleCoroutine()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            float dpi = ((Screen.dpi > 0f) ? Screen.dpi : baselineDPI);
            Vector2 screen = new Vector2(Screen.width, Screen.height);
            if (dpi != storedDPI || screen.x != storedScreen.x || screen.y != storedScreen.y)
            {
                storedDPI = dpi;
                storedScreen = screen;
                SetCanvasScale(dpi, screen);
                yield return null;
                if (OnScreenDimentionsChanged != null)
                {
                    OnScreenDimentionsChanged();
                }
            }
        }
    }

    private void SetCanvasScale(float dpi, Vector2 screen)
    {
        float num = (MVGameControllerBase.WebPlayAsTouch ? 1.5f : 1f);
        if (ScreenSizeOptimizer.IsInHalfResolution && !MVGameControllerBase.WebPlayAsTouch)
        {
            dpi *= 0.5f;
        }
        float num2 = dpi * num / baselineDPI;
        float num3 = screen.x / dpi;
        float num4 = screen.y / dpi;
        float num5 = num * baseInchThresholds.x;
        float num6 = num * baseInchThresholds.y;
        if (num3 < num5 || num4 < num6)
        {
            num2 *= Mathf.Min(num3 / num5, num4 / num6);
        }
        GetComponent<CanvasScaler>().scaleFactor = TouchControls.Available ? num2 * TouchScale : num2;
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }
}
