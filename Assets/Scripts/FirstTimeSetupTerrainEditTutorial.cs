using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FirstTimeSetupTerrainEditTutorial : FirstTimeActivatableElementBase
{
    [SerializeField]
    private List<UIPushOption> pushOptions = new List<UIPushOption>();
    [SerializeField]
    private TerrainCubeModelingControllerTutorial terrainCubeModelingControllerTutorialPrefab;
    private CubeModelingStateMachine cubeModelingStateMachine;
    private MaterialsController materialsController;

    public override bool CanShow
    {
        get
        {
            bool isBlocked = IsBlocked;
            bool activeInHierarchy = gameObject.activeInHierarchy;
            return !isBlocked && activeInHierarchy;
        }
    }

    public FirstTimeSetupTerrainEditTutorial() { }

    public override void OnShow() { }

    public void Initialize(CubeModelingStateMachine cubeModelingStateMachine, MaterialsController materialsController)
    {
        this.cubeModelingStateMachine = cubeModelingStateMachine;
        this.materialsController = materialsController;
    }
}
