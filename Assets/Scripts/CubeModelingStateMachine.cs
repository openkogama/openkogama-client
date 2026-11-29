using System;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;

public class CubeModelingStateMachine : FSMEntity
{
    public bool useLasers;
    public OnCurrentMaterialChangeDelegate OnCurrentMaterialChange;
    private ObscuredByte currentMaterialId;
    private IModelingConstraint constraint;
    private GameObject gameObject;
    private Camera mainCamera;

    public CubePickingInfo SelectedCube { get; set; }
    public MVCubeModelBase TargetCubeModel { get; private set; }
    public Vector3[] CubeCorners { get => default; }
    public byte[] ByteCubeCorners { get => default; }
    public Material CurrentMaterial { get => default; }
    public byte CurrentMaterialId { get => default; set { } }
    public bool CursorVisible { get => default; set { } }

    public delegate void OnCurrentMaterialChangeDelegate(byte currentMaterialId, Material currentMaterial);

    public enum HoverType
    {
        Corner = 0,
        Edge = 1,
        Face = 2,
        None = 3
    }

    public CubeModelingStateMachine(GameObject gameObject) { }

    public void StartEdit(MVCubeModelBase targetCubeModel, IModelingConstraint constraint = null) { }
    public void SetConstraint(IModelingConstraint constraint) { }
    public void EndEdit() { }
    public override void Update() { }
    public HoverType CurrentlyHovered() { return default; }
    public CubePickingInfo DoPicking() { return default; }
    public void RemoveCursors() { }
    public void HandleAudio(IntVector pos, AudioActions action) { }
    public EditCubeChange AddCube() { return default; }
    public CanPerformCubeActionResult CanAddCubeAt(IntVector requestedCubePos, CubePickingInfo requestedCube) { return default; }
    public CanPerformCubeActionResult CanAddCubeAt(IntVector requestedCubePos) { return default; }
    public CanPerformCubeActionResult CanRemoveCubeAt(CubePickingInfo requestedCube) { return default; }
    public bool CanEditCubeAt(IntVector requestedCubePos) { return default; }
    public CanPerformCubeActionResult CanReplaceCube(CubePickingInfo requestedCube, byte materialId) { return default; }
}
