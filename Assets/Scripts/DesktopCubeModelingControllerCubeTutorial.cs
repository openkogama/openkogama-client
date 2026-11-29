using System;
using System.Collections;
using System.Collections.Generic;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DesktopCubeModelingControllerCubeTutorial : MonoBehaviour
{
    [SerializeField]
    private RawImage materialsButtonImage;
    [SerializeField]
    private DesktopCubeModelingToolsController desktopCubeModelingController;
    [SerializeField]
    private GameObject deleteTool;
    [SerializeField]
    private GameObject paintTool;
    [SerializeField]
    private GameObject cubeTool;
    [SerializeField]
    private FirstTimeCubeEditFadeButtons materialButton;
    [SerializeField]
    private DesktopCubeModelingToolsController desktopCubeModelingToolsController;
    [SerializeField]
    private FirstTimeEvent exitFirstTimeEvent;
    private byte defaultMaterial;
    private CubeModelingStateMachine cubeModelingStateMachine;
    private MaterialsController materialsController;
    private bool paintHasBeenActivated;

    public DesktopCubeModelingControllerCubeTutorial() { }

    public void Initialize(CubeModelingStateMachine cubeModelingStateMachine, MaterialsController materialsController) { }
    private void OnFirstTimeState(FirstTimeState firstTimeState, FirstTimeEvent firstTimeEvent) { }
    private void UpdateDelete() { }
    private void UpdatePaint() { }
    private void DeactivateAllToolButtons() { }
    public void SetMaterial(byte materialId) { }
    private void DoSetMaterial(byte materialId) { }
    public void MaterialsPop() { }
    private IEnumerator OverRideIfDefaultMaterial() { return default; }
    private void OnDestroy() { }
}
