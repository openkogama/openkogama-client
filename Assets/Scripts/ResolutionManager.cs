using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class ResolutionManager
{
    public static UnityAction<Vector2> OnReferenceResolution;
    private static CanvasScaler canvasScaler;
    private static float dpiScale = 1f;

    public static Vector2 ReferenceResolution => canvasScaler.referenceResolution;
    public static bool Initialized { get; private set; }

    public static Vector2 PhysicalDistanceToPixels
    {
        get
        {
            return new Vector2(ReferenceResolution.x / (float)Screen.width * dpiScale, ReferenceResolution.y / (float)Screen.height * dpiScale);
        }
    }

    public static Vector2 PixelsToPhysicalDistance
    {
        get
        {
            return new Vector2((float)Screen.width / ReferenceResolution.x / dpiScale, (float)Screen.height / ReferenceResolution.y / dpiScale);
        }
    }

    public static float Scale
    {
        get
        {
            return (float)Screen.width / ReferenceResolution.x;
        }
    }

    public static float InverseScale
    {
        get
        {
            return ReferenceResolution.x / (float)Screen.width;
        }
    }

    public static void Init(CanvasScaler canvasScaler)
    {
        Initialized = true;
        dpiScale = GetScreenDpiScale();
        ResolutionManager.canvasScaler = canvasScaler;
        if (OnReferenceResolution != null)
        {
            OnReferenceResolution(canvasScaler.referenceResolution);
        }
    }

    public static void Destroy()
    {
        canvasScaler = null;
        Initialized = false;
    }

    public static void PostDestroyCleanup()
    {
        if (OnReferenceResolution != null)
        {
            Debug.LogWarning("OnReferenceResolution still have subscribers.");
            OnReferenceResolution = null;
        }
    }

    private static float GetScreenDpiScale()
    {
        float num = (Screen.dpi == 0f) ? 96f : Screen.dpi;
        Vector2 vector = ScreenSizeOptimizer.originalSize;
        if (vector.magnitude == 0f)
        {
            vector = new Vector2(Screen.width, Screen.height);
        }
        float num2 = vector.magnitude / num;
        if (num2 < 4.9f)
        {
            return 1f;
        }
        return num2 / 4.9f;
    }
}
