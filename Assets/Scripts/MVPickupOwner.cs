using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public abstract class MVPickupOwner : MVComponent
{
    private Vector3 lookOrigin = Vector3.one;
    private Vector3 lookDirection = Vector3.one;
    private float prevUpdateLineOfFireTime;
    private const float _updateLineOfFireInterval = 0.5f;
    private bool hasUnlimitedAmmoSetting;
    protected PickupItem currentItem;
    public OnEquipItemDelegate onEquipItem;
    public OnUnequipItemDelegate onUnequipItem;
    public OnHandleFiringDelegate onHandleFiring;
    public Action<bool> OnHolsteredChanged;

    public PickupItem CurrentItem => currentItem;
    public bool IsLocal { get; set; }
    public Vector3 LookOrigin => lookOrigin;
    public Vector3 LookDirection => lookDirection.normalized;
    public bool HasUnlimitedAmmo => hasUnlimitedAmmoSetting;
    public bool InFirstPerson => currentItem != null && !currentItem.IsHolstered && currentItem.FirstPerson;
    public bool HasGunWithAmmo => currentItem != null && !currentItem.IsHolstered && currentItem.GunMode;
    public bool PickupItemIsInHand => !CurrentItem.IsHolstered && CurrentItem.Type != AvatarItemType.Hand;
    public MVWorldObjectClient WorldObjectOwner => worldObjectParent;
    public virtual HashSet<int> IgnoreWOIDs => worldObjectParent.WorldIDsRecursive;

    public delegate void OnEquipItemDelegate(PickupItem equippedItem);

    public delegate void OnUnequipItemDelegate(PickupItem unequippedItem);

    public delegate void OnHandleFiringDelegate(bool isFiring);

    protected MVPickupOwner() { }

    protected abstract void SetupItemTransform();
    protected abstract void Unequip();

    protected override void Awake()
    {
        base.Awake();
        prevUpdateLineOfFireTime = Time.time;
    }

    public float GetAbsolutProjectileSpeed(float projectileSpeed)
    {
        float magnitude = (lookDirection - lookDirection.normalized).magnitude;
        return projectileSpeed + magnitude;
    }

    public void HandleFire(bool inputFire, MVRuntimeDataVariable isFiringRuntimeVariable)
    {
        SetLineOfFireLocal();
        bool flag = (bool)CurrentItem && CurrentItem.CanFire() && inputFire;
        if ((bool)isFiringRuntimeVariable.Value != flag)
        {
            isFiringRuntimeVariable.Value = flag;
        }
        if (flag && Time.time - prevUpdateLineOfFireTime > 0.5f)
        {
            MVGameControllerBase.OperationRequests.UpdateLineOfFire(worldObjectParent.Id, lookDirection, lookOrigin);
            prevUpdateLineOfFireTime = Time.time;
        }
    }

    public void SetLineOfFire(Vector3 lookOrigin, Vector3 lookDirection)
    {
        this.lookOrigin = lookOrigin;
        this.lookDirection = lookDirection;
    }

    protected void Init(MVRuntimeDataVariable currentItemRuntimeVariable, MVRuntimeDataVariable isFiringRuntimeVariable)
    {
        currentItemRuntimeVariable.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(currentItemRuntimeVariable.OnChange, (MVRuntimeDataVariable.OnChangeDelegate)((object item) =>
        {
            UpdateCurrentItem((Dictionary<object, object>)item);
        }));
        UpdateCurrentItem((Dictionary<object, object>)currentItemRuntimeVariable.Value);
        isFiringRuntimeVariable.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(isFiringRuntimeVariable.OnChange, (MVRuntimeDataVariable.OnChangeDelegate)((object value) =>
        {
            HandleFiring((bool)value);
        }));
    }

    protected void InitializeSettings(bool hasUnlimitedAmmoSetting)
    {
        this.hasUnlimitedAmmoSetting = hasUnlimitedAmmoSetting;
    }

    private Vector3 GetLookDirectionWithAddedVelocityMagnitude(Vector3 lookDirection)
    {
        MVRigidBody enabledMonoBehaviourHighestInHierarchy = MVWorldObjectClientManager.GetEnabledMonoBehaviourHighestInHierarchy<MVRigidBody>(gameObject);
        if (enabledMonoBehaviourHighestInHierarchy == null)
        {
            return lookDirection;
        }
        float num = Vector3.Dot(enabledMonoBehaviourHighestInHierarchy.Velocity.normalized, LookDirection.normalized);
        if (num <= 0f)
        {
            return lookDirection;
        }
        return enabledMonoBehaviourHighestInHierarchy.Velocity.magnitude * num * lookDirection + lookDirection;
    }

    public void SetLineOfFireLocal()
    {
        Vector3 fireDirection = MVGameControllerBase.MainCameraManager.FireDirection;
        Vector3 fireOrigin = MVGameControllerBase.MainCameraManager.FireOrigin;
        fireDirection = GetLookDirectionWithAddedVelocityMagnitude(fireDirection.normalized);
        SetLineOfFire(fireOrigin, fireDirection);
    }

    private void ChangeCurrentItem(Dictionary<object, object> newState) { }
    private bool IsNewItem(Dictionary<object, object> newState) { return default; }
    private void UpdateCurrentItem(Dictionary<object, object> newState) { }
    private void CheckItemHolstering(UpdateItemState state) { }

    private void CheckResetAmmo(UpdateItemState state)
    {
        if ((state & UpdateItemState.ResetAmmo) != UpdateItemState.None)
        {
            currentItem.ResetAmmo();
        }
    }

    private Transform GetTargetHolsterTransform()
    {
        Transform result = null;
        if (WorldObjectOwner is MVAvatar mVAvatar)
        {
            result = mVAvatar.Body.BodyData.GetPartBone(BodyData.PartIndex.Holster);
        }
        return result;
    }

    private void HandleFiring(bool isFiring)
    {
        if (onHandleFiring != null)
        {
            onHandleFiring(isFiring);
        }
        if (currentItem != null)
        {
            if (isFiring)
            {
                currentItem.TriggerBegin(worldObjectParent.Id);
            }
            else
            {
                currentItem.TriggerEnd();
            }
        }
    }

    protected void CreateAndEquipNewItem(Dictionary<object, object> newState) { }
    protected PickupItem CreateAvatarItem(AvatarItemType type, int variantId) { return default; }
}
