using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Tools;
using MV.Common;
using UnityEngine;

public class UseInteractorHandler : MVComponent
{
    private const UseGUIResult UseGui = UseGUIResult.NoUseButton | UseGUIResult.NoCost | UseGUIResult.CanAfford | UseGUIResult.CannotAfford;
    private Dictionary<int, UseInteractor> useInteractors = new Dictionary<int, UseInteractor>();
    private List<int> removeList = new List<int>();
    private ColliderCollection triggingColliders;
    private MVInteractableBase interactionBase;
    private int ownerWoId = -1;

    public ColliderCollection TriggingColliders => triggingColliders;

    public UseInteractorHandler() { }

    public void Init(int ownerWoId, Collider baseCollider) { }

    public void AddUseInteractor(UseInteractor useInteractor)
    {
        useInteractors.Add(useInteractor.WoOwnerID, useInteractor);
    }

    public void RemoveUseInteractor(UseInteractor useInteractor)
    {
        useInteractors.Remove(useInteractor.WoOwnerID);
    }

    private void UpdateInteractorsWOID() { }

    private void Update()
    {
        UpdateInteractorsWOID();
        UpdateUseVisuals();
    }

    private void UpdateUseVisuals()
    {
        if (!MVGameControllerBase.SpawnRoleDataMediatorLocal.SpawnRoleModeTypeWrapper.IsInMode(SpawnRoleModeType.Playing))
        {
            return;
        }
        bool flag = false;
        ShowUseOption option = ShowUseOption.Normal;
        int woId = 0;
        if (useInteractors.Count > 0)
        {
            UseInteractor useInteractor = SortByDistance()[0];
            if (useInteractor.GetInteractorCanBeUsed(ownerWoId, interactionBase))
            {
                option = useInteractor.GetGUIShowOptions();
                if ((useInteractor.EvaluateRequirementsUsability() & (UseGUIResult.NoUseButton | UseGUIResult.NoCost | UseGUIResult.CanAfford | UseGUIResult.CannotAfford)) > UseGUIResult.NoUseButton)
                {
                    flag = true;
                    woId = useInteractor.WoOwnerID;
                }
            }
        }
        if (flag)
        {
            MVGameControllerBase.PlayModeUI.ShowEUseIcon(option, woId);
        }
        else
        {
            MVGameControllerBase.PlayModeUI.HideEUseIcon();
        }
    }

    private List<UseInteractor> SortByDistance() { return default; }

    public bool Use()
    {
        UpdateInteractorsWOID();
        if (useInteractors.Count == 0)
        {
            return false;
        }
        UseInteractor useInteractor = null;
        List<UseInteractor> list = SortByDistance();
        foreach (UseInteractor item in list)
        {
            if (item.GetInteractorCanBeUsed(ownerWoId, interactionBase) && item.Use(worldObjectParent.Id))
            {
                item.PayUseCost();
                useInteractor = item;
                break;
            }
        }
        if (useInteractor != null)
        {
            if (useInteractor.Reset)
            {
                Reset();
            }
            return true;
        }
        return false;
    }

    public bool ClosestUseInteractorHasUseIconInVehicle() { return default; }

    public void Reset()
    {
        useInteractors.Clear();
    }
}
