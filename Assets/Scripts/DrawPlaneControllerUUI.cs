using System;
using MV.WorldObject;
using UnityEngine;

public class DrawPlaneControllerUUI : MonoBehaviour
{
    private bool inputEnabled;
    [SerializeField]
    protected WorldEditorDrawPlane worldEditorDrawPlane;

    public bool IsDrawPlaneActive { get => default; }
    public bool InputEnabled { get => default; set { } }
    public int Altitude { get => default; }
    public DrawPlaneAxis Orientation { get => default; set { } }
    public Vector3 Pos { get => default; }

    public DrawPlaneControllerUUI() { }

    public void Initialize() { }
    public bool Pick(ref Vector3 hit) { return default; }
    public void DrawPlaneToModel(GameObject gameObject) { }
    public void ToggleDrawPlane() { }
    public void HideDrawPlane() { }
    public void ReturnDrawPlaneToLandscape() { }
    public bool GetCubePosOnDrawplane(GameObject gameObject, out IntVector intVectorHitPosition) { intVectorHitPosition = default; return default; }
    public void MoveDrawPlane(int dir) { }
}
