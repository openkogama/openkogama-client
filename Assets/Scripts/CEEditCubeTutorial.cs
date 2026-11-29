using System;
using System.Collections.Generic;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.EventSystems;

public class CEEditCubeTutorial : ESStateBase
{
    private int targetCubeModelId;
    private bool exiting;
    private IModelingConstraint constraint;
    private ConstraintVisualizer constraintVisualizer;
    private EditableCubeModelWrapper cubeModelWrapper;
    private static HashSet<FirstTimeEvent> successEvents;
    private static HashSet<FirstTimeEvent> disableCubeModelingEvents;
    private static HashSet<FirstTimeEvent> enableCubeModelingEvents;
    private float oneCubeDistance;
    private float multiCubeDistance;
    private Vector3 focusOffset;
    private FirstTimeCubeModelBlinker blinker;
    private bool hasExited;
    private IntVector zeroPos;
    private Dictionary<EditCubeChange, bool> firstTimeEventChangeCheck;
    private bool bordersExpanded;
    private MVCubeModelInstance selectedInstance;
    private CubeModelingStateMachine CMSM;
    private int mainCameraDefaultMask;
    private ResettingBookkeeping resettingBookkeeping;
    private bool disableCubeModeling;
    private bool enableCubemodeling;

    private MVCubeModelBase TargetCubeModel { get => default; set { } }

    private class ResettingBookkeeping
    {
        private int resettingBeginTime;
        public int resettingDelay;
        private bool doReset;
        public bool isResetting;

        public bool DoReset { get => default; }
        public bool ReadyToReset { get => default; }

        public ResettingBookkeeping() { }

        public void InitializeResetting(int resettingDelay) { }
        public void StartResetting() { }
    }

    public CEEditCubeTutorial() { }
    static CEEditCubeTutorial() { }

    public override void Enter(EditorStateMachine e) { }
    public override void Execute(EditorStateMachine e) { }
    private void HandleCubeModelingEnabling(FirstTimeEvent firstTimeEvent) { }
    public override void Exit(EditorStateMachine esm) { }
    private void SetFocus(float distance) { }
    private void SetupBlinker() { }
    private void CreateConstraint() { }
    private void OnClosed() { }
    private void OnEditCubeChange(int cubeCount, EditCubeChange editCubeChange) { }
    private Dictionary<EditCubeChange, bool> GetFirstTimeEventCheck() { return default; }
    private void SetFirstTimeEventsHappened(FirstTimeState firstTimeState, FirstTimeEvent firstTimeEvent) { }
    private bool DoReset() { return default; }
}
