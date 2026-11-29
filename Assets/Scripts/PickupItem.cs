using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public abstract class PickupItem : MonoBehaviour
{
    [SerializeField]
    protected Transform muzzlePoint;
    [SerializeField]
    protected Transform holsterTransformOffset;
    [SerializeField]
    protected Transform firstPersonTransform;
    [SerializeField]
    protected Transform handTransform;
    [SerializeField]
    protected Transform center;
    [SerializeField]
    protected MeshRenderer[] meshRenderers;
    public MVPickupOwner owner;
    protected bool firedThisFrame;
    private Transform originalParent;
    private Vector3 originalPos;
    private Quaternion originalRot;
    private Vector3 originalScale;

    public abstract AvatarItemType Type { get; }
    public abstract int MaxAmmo { get; }
    public virtual int Quantity { get => default; }
    public virtual Color CrossHairColor { get => default; }
    public virtual float ChargeState { get => default; }
    public virtual bool FirstPerson { get => default; }
    public virtual bool GunMode { get => default; }
    public virtual bool IsHandEquippable { get => default; }
    public virtual bool ThirdPersonGunMode { get => default; }
    public virtual bool CanHolster { get => default; }
    public virtual bool HasUnlimitedAmmo { get => default; }
    public virtual bool HasPercentageAmmo { get => default; }
    public virtual bool CanUnequip { get => default; }
    protected virtual bool IsAmmoDepleted { get => default; }
    public bool IsHolstered { get; private set; }
    public Vector3 Origin { get => default; }
    public bool IsInFirstPersonMode { get => default; }
    public bool IsAmmoEmpty { get => default; }
    public int VariantID { get; set; }
    public bool AbleToFire { get; set; }

    protected PickupItem() { }

    public static GameObject InstantiatePickupItem(AvatarItemType type, int variantId) { return default; }
    public void HolsterPickup(Transform targetHolsterTransform) { }
    public void UnholsterPickup() { }
    public void EnterFirstPersonView(MVCameraBase camera) { }
    public void EquipToHand(Transform hand) { }
    public void LeaveFirstPersonView() { }
    private void RevertToOriginalTransform() { }
    public virtual bool CanFire() { return default; }
    public virtual void TriggerBegin(int instigatorActorNr) { }
    public virtual void TriggerEnd() { }
    public virtual void OnStateChanged(Dictionary<object, object> newState) { }
    public virtual void OnEquip() { }
    public virtual void OnUnequip() { }
    public virtual void ResetAmmo() { }
    public virtual void OnLeaveVehicleWithWeapon() { }
    public virtual void OnEnterVehicleWithWeapon() { }
    protected virtual void OnHolstered() { }
    protected virtual void OnUnholstered() { }
    protected virtual int CalculateMaxAmmo(int defaultAmmo) { return default; }
    public virtual void UpdateWithDirection(Vector3 dir) { }
    public bool GetAndResetFiredThisFrame() { return default; }
    public static GameObject CloneCubeModelInstance(MVCubeModelInstance cmb, bool forceVisible = false) { return default; }
    private static GameObject InstantiateMeleeWeapon(int variantId) { return default; }
}
