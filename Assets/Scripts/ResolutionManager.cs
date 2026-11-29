using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class ResolutionManager
{
    public static UnityAction<Vector2> OnReferenceResolution;
    private static CanvasScaler canvasScaler;
    private static float dpiScale;

    public static Vector2 ReferenceResolution { get => default; }
    public static bool Initialized { get; private set; }
    public static Vector2 PhysicalDistanceToPixels { get => default; }
    public static Vector2 PixelsToPhysicalDistance { get => default; }
    public static float Scale { get => default; }
    public static float InverseScale { get => default; }

    static ResolutionManager() { }

    public static void Init(CanvasScaler canvasScaler) { }
    public static void Destroy() { }
    public static void PostDestroyCleanup() { }
    private static float GetScreenDpiScale() { return default; }
}
