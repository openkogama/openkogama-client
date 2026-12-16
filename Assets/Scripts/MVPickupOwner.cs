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
            ChangeCurrentItem((Dictionary<object, object>)item);
        }));
        ChangeCurrentItem((Dictionary<object, object>)currentItemRuntimeVariable.Value);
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

    private void ChangeCurrentItem(Dictionary<object, object> newState)
    {
        if (newState == null)
        {
            return;
        }
        if (!newState.ContainsKey("type"))
        {
            Unequip();
        }
        else if (IsNewItem(newState))
        {
            CreateAndEquipNewItem(newState);
        }
        else
        {
            UpdateCurrentItem(newState);
        }
    }

    private bool IsNewItem(Dictionary<object, object> newState)
    {
        int num = 0;
        AvatarItemType avatarItemType = (AvatarItemType)newState["type"];
        if (newState.TryGetValue("variantId", out var value))
        {
            num = (int)value;
        }
        if (currentItem != null)
        {
            if (avatarItemType == currentItem.Type)
            {
                return num != currentItem.VariantID;
            }
            return true;
        }
        return true;
    }

    private void UpdateCurrentItem(Dictionary<object, object> newState)
    {
        UpdateItemState state = UpdateItemState.None;
        if (newState.TryGetValue("updateItemState", out var value))
        {
            state = (UpdateItemState)value;
        }
        currentItem.OnStateChanged(newState);
        CheckItemHolstering(state);
        CheckResetAmmo(state);
    }

    private void CheckItemHolstering(UpdateItemState state)
    {
        if (!currentItem.CanHolster)
        {
            return;
        }
        if ((state & UpdateItemState.Holster) != UpdateItemState.None && !currentItem.IsHolstered)
        {
            Transform targetHolsterTransform = GetTargetHolsterTransform();
            if (targetHolsterTransform != null)
            {
                currentItem.HolsterPickup(targetHolsterTransform);
                OnHolsteredChanged?.Invoke(obj: true);
            }
        }
        if ((state & UpdateItemState.Unholster) != UpdateItemState.None && currentItem.IsHolstered)
        {
            currentItem.UnholsterPickup();
            OnHolsteredChanged?.Invoke(obj: false);
        }
    }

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

    protected void CreateAndEquipNewItem(Dictionary<object, object> newState)
    {
        AvatarItemType type = (AvatarItemType)newState["type"];
        int variantId = 0;
        if (newState.TryGetValue("variantId", out var value))
        {
            variantId = (int)value;
        }
        PickupItem pickupItem = CreateAvatarItem(type, variantId);
        if (pickupItem == null)
        {
            Debug.LogError("AvatarItem is null. This is thought to be cheaters manipulating equip data. Equipping Hand.");
            pickupItem = CreateAvatarItem(AvatarItemType.Hand, variantId);
        }
        pickupItem.owner = this;
        base.gameObject.AddComponent<FadeableObject>();
        pickupItem.gameObject.AddComponent<FadeableAvatarObject>().Initialize(base.gameObject);
        if (currentItem != pickupItem)
        {
            Unequip();
        }
        currentItem = pickupItem;
        currentItem.OnStateChanged(newState);
        SetupItemTransform();
        if (onEquipItem != null)
        {
            onEquipItem(currentItem);
        }
    }

    protected PickupItem CreateAvatarItem(AvatarItemType type, int variantId)
    {
        GameObject gameObject = PickupItem.InstantiatePickupItem(type, variantId);
        if (gameObject == null)
        {
            Debug.LogWarning("Cannot equip avatarItemType: " + type.ToString() + ", since prefab was not found");
            return null;
        }
        PickupItem component = gameObject.GetComponent<PickupItem>();
        if (component == null)
        {
            Debug.LogWarning("Item to equip is missing the AvatarItem script");
            return component;
        }
        component.VariantID = variantId;
        return component;
    }
}
