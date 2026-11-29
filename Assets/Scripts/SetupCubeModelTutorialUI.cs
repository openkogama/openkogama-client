using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class SetupCubeModelTutorialUI : MonoBehaviour, IHandleCubeEditTutorial
{
    protected CubeModelingStateMachine cubeModelingStateMachine;
    [SerializeField]
    private DesktopCubeModelingControllerCubeTutorial desktopCubeModelTutorialControllerPrefab;
    [SerializeField]
    private MaterialsController materialsController;

    public SetupCubeModelTutorialUI() { }

    public void Initialize(CubeModelingStateMachine cubeModelingStateMachine) { }
    public void PushCubeEditCubeTutorialTools(UnityAction closeAction) { }
}
