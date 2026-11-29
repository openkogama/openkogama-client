using System;
using MV.WorldObject;
using UnityEngine;

public static class DrawPlane
{
    private static DrawPlaneControllerUUI drawPlaneController;

    public static bool IsDrawPlaneActive { get => default; }
    public static int Altitude { get => default; }
    public static DrawPlaneAxis Orientation { get => default; set { } }
    public static Vector3 Pos { get => default; }
    public static bool InputEnabled { get => default; set { } }

    public static void Initialize(DrawPlaneControllerUUI drawPlaneController) { }
    public static void Reset() { }
    public static bool Pick(ref Vector3 hit) { return default; }
    public static void DrawPlaneToModel(GameObject gameObject) { }
    public static void ToggleDrawPlane() { }
    public static void HideDrawPlane() { }
    public static void ReturnDrawPlaneToLandscape() { }
    public static bool GetCubePosOnDrawplane(GameObject gameObject, out IntVector intVectorHitPosition) { intVectorHitPosition = default; return default; }
    public static void MoveDrawPlane(int dir) { }
}
