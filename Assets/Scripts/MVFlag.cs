using System;
using System.Collections.Generic;
using UnityEngine;

public class MVFlag : MVGamePointRewardLogicObject
{
    private TriggerBoxEvents triggerBoxEvents;
    private bool initializedInWorld;
    private WorldObjectEnableController worldObjectEnableController;
    private UseInteractor useInteractor;
    private const UseGUIResult purchaseOptions = UseGUIResult.CanAfford | UseGUIResult.CannotAfford;
    private FlagObject flagObject;

    public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.Flag;
    protected override bool HasVisualsInPlaymode => true;
    public override Vector3 WorldPivot => transform.position;

    public MVFlag(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, PrefabPool.Instance.MVFlagPrefab, worldObjects)
    {
        flagObject = (FlagObject)component;
        triggerBoxEvents = flagObject.TriggerBoxEvents;
        triggerBoxEvents.TriggerEnter += triggerBoxEvents_TriggerEnter;
        interactionFlags |= InteractionFlags.CanUseGameCoins | InteractionFlags.CanUseTeam | InteractionFlags.CanEarnGamePoints;
    }

    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position)
    {
        Vector3 vector = Vector3.one * 2f;
        vector.z = 1f;
        vector.x = 1f;
        return SharedCubeFunctions.GetClosestGridPoint(position, gameObject.transform.rotation, gridSize, vector);
    }

    public override void Initialize()
    {
        SetupUseInteractor();
        base.Initialize();
        if (MVGameControllerBase.Game.WinningConditionManager.GetSingletonWinnerConditionByType<FlagReachedClient>() == null)
        {
            MVGameControllerBase.Game.WinningConditionManager.CreateWinnerCondition<FlagReachedClient>(new object[0]);
        }
        initializedInWorld = true;
        useInteractor.UpdateData(Data);
        worldObjectEnableController = gameObject.GetComponentInChildren<WorldObjectEnableController>();
        SetupCulling(flagObject.VisualObject);
    }

    private void SetupUseInteractor() { }

    public override void OnDataUpdate()
    {
        base.OnDataUpdate();
        useInteractor.UpdateData(Data);
    }

    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e)
    {
        if (worldObjectEnableController.EnableState == EnableState.Enable && (useInteractor.EvaluateRequirementsUsability() & (UseGUIResult.CanAfford | UseGUIResult.CannotAfford)) == 0)
        {
            DoCaptureFlag(e.instigatorWOID);
        }
    }

    private bool DoCaptureFlag(int instigator)
    {
        MVGameControllerBase.OperationRequests.ReportCaptureFlag(Id);
        return true;
    }

    public override void Destroy() { }
}
