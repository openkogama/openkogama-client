using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class UseInteractor
{
    private readonly UseInteractorVisualization useInteractorVisuals;
    private readonly int woOwnerID;
    private readonly Func<int, bool> useFunction;
    private readonly Collider triggerCollider;
    private readonly bool reset;
    private readonly Func<int, MVInteractableBase, bool> checkCanUseFunction;

    public bool Reset => reset;
    public Collider TriggerCollider => triggerCollider;
    public int WoOwnerID => woOwnerID;
    public bool UsedInVehicles { get; }
    public bool UsedDirectlyInVehicles { get; }

    public UseInteractor(MVWorldObjectClient wo, GameObject owner, bool reset, Collider triggerCollider, Func<int, bool> useFunction, Func<int, MVInteractableBase, bool> checkCanUseFunction = null, float yOffset = 2.5f, bool usedInVehicles = false, bool usedDirectlyInVehicles = true) { }

    public bool GetInteractorCanBeUsed(int woId, MVInteractableBase avatarInteractable)
    {
        if (checkCanUseFunction != null)
        {
            return checkCanUseFunction(woId, avatarInteractable);
        }
        return true;
    }

    public bool Use(int userWoID)
    {
        if ((EvaluateRequirementsUsability() & UseGUIResult.CannotAfford) != UseGUIResult.CannotAfford)
        {
            return useFunction(userWoID);
        }
        if ((EvaluateRequirementsUsability() & UseGUIResult.CannotAfford) == UseGUIResult.CannotAfford)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add((byte)10, woOwnerID);
            Dictionary<object, object> data = dictionary;
            NotificationController.OnNotificationReceived(NotificationType.Requirement, data);
        }
        return false;
    }

    private UseInteractorHandler GetUseInteractorHandler(int woID)
    {
        return MVGameControllerBase.WOCM.GetWorldObjectClient(woID)?.GameObject.GetComponent<UseInteractorHandler>();
    }

    public void TriggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    public void TriggerBoxEvents_TriggerExit(object sender, TriggerEventArgs e) { }

    public void UpdateData(Dictionary<object, object> data)
    {
        useInteractorVisuals.UpdateData(data, woOwnerID);
    }

    public void AddRequirement(UseRequirement useRequirement)
    {
        useInteractorVisuals.AddUseRequirement(useRequirement);
    }

    public UseGUIResult EvaluateRequirementsUsability()
    {
        return useInteractorVisuals.EvaluateUsability();
    }

    public bool HasUseRequirements()
    {
        return useInteractorVisuals.HasUseRequirements;
    }

    public ShowUseOption GetGUIShowOptions()
    {
        return useInteractorVisuals.GetShowOptions();
    }

    public void PayUseCost()
    {
        useInteractorVisuals.PayUseCost();
    }

    public void OnDestroy(Dictionary<object, object> data)
    {
        useInteractorVisuals.DestroyRequirementObjects(data);
    }
}
