using System;
using System.Collections.Generic;
using UnityEngine;

public class EditorStateMachine : FSMEntity
{
    private SelectionController selectionController;
    private MainCameraManager weCamera;
    private CubeModelingStateMachine cubeModelingStateMachine;
    private MVNetworkSelector networkSelector;
    private GameObject gameObject;

    public MVNetworkSelector NetworkSelector { get => default; }
    public MainCameraManager MainCameraManager { get => default; }
    public bool GridMode { get; set; }
    public bool MuzzleEditMode { get; set; }
    public CubeModelingStateMachine CubeModelingStateMachine { get => default; }
    public EditorEvent CurEvent { get => default; }
    public EditorEvent PrevEvent { get => default; }
    public EditorEvent NextEvent { get => default; }
    public ISelectionController SelectionController { get => default; }
    public HashSet<int> SelectedIDs { get => default; }
    public HashSet<MVWorldObjectClient> SelectedWOs { get => default; }
    public MVWorldObjectClient SingleSelectedWO { get => default; }
    public int ParentGroupID { get => default; }
    public MVGroup ParentGroup { get => default; }
    public bool ParentGroupIsRoot { get => default; }
    public GameObject GameObject { get => default; }

    private EditorStateMachine(GameObject gameObject) { }
    public EditorStateMachine(GameObject gameObject, Vector3 avatarEditModeCenterPos) { }
    public EditorStateMachine(GameObject gameObject, ContextMenuController contextMenuController, GizmoController gizmoController) { }

    public void EnterGroup(MVGroup group) { }
    public int ExitGroup() { return default; }
    public int ExitGroupToRoot() { return default; }
    public WorldObjectClientRef Select(bool addToSelection, int layerMask = -5) { return default; }
    public WorldObjectClientRef Select(VoxelHit hit, bool addToSelection) { return default; }
    public void DeSelectWorldObject(MVWorldObjectClient wo) { }
    public WorldObjectClientRef SelectWO(int id, bool addToSelection, bool showVisuals = true) { return default; }
    public void DeSelectAll() { }
    public void DeSelectAllExcept(int id) { }
    public bool IsSelected(int id) { return default; }
    public override void Update() { }
}
