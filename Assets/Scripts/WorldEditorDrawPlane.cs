using System;
using MV.WorldObject;
using UnityEngine;

public class WorldEditorDrawPlane : MonoBehaviour
{
    private const float CUBE_OFFSET = 0.5f;
    private const int MeshScale = 100;
    private Camera mainCamera;
    public AltitudeChangedDelegate OnAltitudeChanged;
    public GameObject DrawPlaneVisualization;
    public GameObject DrawPlaneCursor;
    private GameObject _targetGameObject;
    private bool isActive;
    private int _altitude;
    private DrawPlaneAxis drawPlaneAxis;
    private float lastMovePlaneDelta;
    private Plane editorPlane;
    private Vector3 _cachedPos;

    public GameObject TargetGameObject { set { } }
    public bool IsOnLandscape { get => default; }
    public Vector3 Pos { get => default; private set { } }
    public bool Active { get => default; set { } }
    public int Altitude { get => default; private set { } }
    public DrawPlaneAxis Orientation { get => default; set { } }

    public delegate void AltitudeChangedDelegate(int altitude);

    public WorldEditorDrawPlane() { }

    public void CachePos() { }
    public void ReturnDrawPlaneToLandscape() { }
    public void RestorePos() { }
    public void Awake() { }
    private void GenerateDrawPlane(GameObject drawPlane) { }
    private void GenerateMesh(Mesh mesh, bool scale = true) { }
    private void SetLayer(int layer) { }
    public void SetToCameraPos() { }
    public void SetToGridAlignedPos(Vector3 pos) { }
    public void SetToTargetGameObjectZero() { }
    private void UpdateEditorPlanePosition() { }
    public bool GetCubePosOnDrawplane(GameObject gameObject, out IntVector intVectorHitPos) { intVectorHitPos = default; return default; }
    private void UpdateAltitude() { }
    private void Update() { }
    private void FollowAvatar() { }
    private Vector3 GetDirectionVector() { return default; }
    public void MoveDrawPlane(int dir) { }
    public void SetDrawPlaneHeight(float height) { }
    public bool Pick(ref Vector3 hit) { return default; }
    private bool RayCast(Ray ray, ref Vector3 hit, bool ignoreActiveFlag) { return default; }
    private Vector3 GetCubePlaceOffset() { return default; }
    private Vector3 GetOffsetVector() { return default; }
}
