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
    public static Vector2 PhysicalDistanceToPixels { get => default; }
    public static Vector2 PixelsToPhysicalDistance { get => default; }
    public static float Scale { get => default; }
    public static float InverseScale { get => default; }

    static ResolutionManager() { }

    public static void Init(CanvasScaler canvasScaler) { }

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

    private static float GetScreenDpiScale() { return default; }
}
