using System;
using System.Collections.Generic;
using UnityEngine;

public class UseInteractor
{
    private readonly UseInteractorVisualization useInteractorVisuals;
    private readonly int woOwnerID;
    private readonly Func<int, bool> useFunction;
    private readonly Collider triggerCollider;
    private readonly bool reset;
    private readonly Func<int, MVInteractableBase, bool> checkCanUseFunction;

    public bool Reset { get => default; }
    public Collider TriggerCollider { get => default; }
    public int WoOwnerID { get => default; }
    public bool UsedInVehicles { get; }
    public bool UsedDirectlyInVehicles { get; }

    public UseInteractor(MVWorldObjectClient wo, GameObject owner, bool reset, Collider triggerCollider, Func<int, bool> useFunction, Func<int, MVInteractableBase, bool> checkCanUseFunction = null, float yOffset = 2.5f, bool usedInVehicles = false, bool usedDirectlyInVehicles = true) { }

    public bool GetInteractorCanBeUsed(int woId, MVInteractableBase avatarInteractable) { return default; }
    public bool Use(int userWoID) { return default; }
    private UseInteractorHandler GetUseInteractorHandler(int woID) { return default; }
    public void TriggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    public void TriggerBoxEvents_TriggerExit(object sender, TriggerEventArgs e) { }
    public void UpdateData(Dictionary<object, object> data) { }
    public void AddRequirement(UseRequirement useRequirement) { }
    public UseGUIResult EvaluateRequirementsUsability() { return default; }
    public bool HasUseRequirements() { return default; }
    public ShowUseOption GetGUIShowOptions() { return default; }
    public void PayUseCost() { }
    public void OnDestroy(Dictionary<object, object> data) { }
}
