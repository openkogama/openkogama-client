using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstTimeSetupTerrainEditTutorial : FirstTimeActivatableElementBase
{
    [SerializeField]
    private List<UIPushOption> pushOptions;
    [SerializeField]
    private TerrainCubeModelingControllerTutorial terrainCubeModelingControllerTutorialPrefab;
    private CubeModelingStateMachine cubeModelingStateMachine;
    private MaterialsController materialsController;

    public override bool CanShow { get => default; }

    public FirstTimeSetupTerrainEditTutorial() { }

    public override void OnShow() { }
    public void Initialize(CubeModelingStateMachine cubeModelingStateMachine, MaterialsController materialsController) { }
}
