using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public abstract class MVPickupOwner : MVComponent
{
    private Vector3 lookOrigin;
    private Vector3 lookDirection;
    private float prevUpdateLineOfFireTime;
    private const float _updateLineOfFireInterval = 0.5f;
    private bool hasUnlimitedAmmoSetting;
    protected PickupItem currentItem;
    public OnEquipItemDelegate onEquipItem;
    public OnUnequipItemDelegate onUnequipItem;
    public OnHandleFiringDelegate onHandleFiring;
    public Action<bool> OnHolsteredChanged;

    public PickupItem CurrentItem { get => default; }
    public bool IsLocal { get; set; }
    public Vector3 LookOrigin { get => default; }
    public Vector3 LookDirection { get => default; }
    public bool HasUnlimitedAmmo { get => default; }
    public bool InFirstPerson { get => default; }
    public bool HasGunWithAmmo { get => default; }
    public bool PickupItemIsInHand { get => default; }
    public MVWorldObjectClient WorldObjectOwner { get => default; }
    public virtual HashSet<int> IgnoreWOIDs { get => default; }

    public delegate void OnEquipItemDelegate(PickupItem equippedItem);

    public delegate void OnUnequipItemDelegate(PickupItem unequippedItem);

    public delegate void OnHandleFiringDelegate(bool isFiring);

    protected MVPickupOwner() { }

    protected abstract void SetupItemTransform();
    protected abstract void Unequip();
    protected override void Awake() { }
    public float GetAbsolutProjectileSpeed(float projectileSpeed) { return default; }
    public void HandleFire(bool inputFire, MVRuntimeDataVariable isFiringRuntimeVariable) { }
    public void SetLineOfFire(Vector3 lookOrigin, Vector3 lookDirection) { }
    protected void Init(MVRuntimeDataVariable currentItemRuntimeVariable, MVRuntimeDataVariable isFiringRuntimeVariable) { }
    protected void InitializeSettings(bool hasUnlimitedAmmoSetting) { }
    private Vector3 GetLookDirectionWithAddedVelocityMagnitude(Vector3 lookDirection) { return default; }
    public void SetLineOfFireLocal() { }
    private void ChangeCurrentItem(Dictionary<object, object> newState) { }
    private bool IsNewItem(Dictionary<object, object> newState) { return default; }
    private void UpdateCurrentItem(Dictionary<object, object> newState) { }
    private void CheckItemHolstering(UpdateItemState state) { }
    private void CheckResetAmmo(UpdateItemState state) { }
    private Transform GetTargetHolsterTransform() { return default; }
    private void HandleFiring(bool isFiring) { }
    protected void CreateAndEquipNewItem(Dictionary<object, object> newState) { }
    protected PickupItem CreateAvatarItem(AvatarItemType type, int variantId) { return default; }
}
