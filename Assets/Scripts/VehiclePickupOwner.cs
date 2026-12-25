using System;
using MV.Common;
using UnityEngine;
using Object = UnityEngine.Object;

public class VehiclePickupOwner : MVPickupOwner
{
    private Transform mountTransform;

    public VehiclePickupOwner() { }

    public void Init(MVRuntimeDataVariable currentItemRuntimeVariable, MVRuntimeDataVariable isFiringRuntimeVariable, Transform mountTransform)
    {
        Init(currentItemRuntimeVariable, isFiringRuntimeVariable);
        this.mountTransform = mountTransform;
    }

    public void OnLocalObjectsDestroyed()
    {
        Debug.Log("OnLocalObjectsDestroyed");
        IsLocal = false;
    }

    protected override void SetupItemTransform()
    {
        currentItem.transform.parent = mountTransform;
        currentItem.transform.localPosition = Vector3.zero;
        currentItem.transform.localRotation = Quaternion.identity;
        currentItem.OnEquip();
    }

    protected override void Unequip()
    {
        if (!(currentItem == null) && !currentItem.IsHolstered)
        {
            currentItem.OnUnequip();
            Object.Destroy(currentItem.gameObject);
            currentItem = null;
            if (onUnequipItem != null)
            {
                onUnequipItem(null);
            }
        }
    }
}
