using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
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
    protected MeshRenderer[] meshRenderers = new MeshRenderer[0];
    public MVPickupOwner owner;
    protected bool firedThisFrame;
    private Transform originalParent;
    private Vector3 originalPos;
    private Quaternion originalRot;
    private Vector3 originalScale;

    public abstract AvatarItemType Type { get; }
    public abstract int MaxAmmo { get; }
    public virtual int Quantity => 0;
    public virtual Color CrossHairColor => Color.green;
    public virtual float ChargeState => 0f;
    public virtual bool FirstPerson => firstPersonTransform != null && !ScriptHooks.Flag("third_person");
    public virtual bool GunMode => true;
    public virtual bool IsHandEquippable => handTransform != null;
    public virtual bool ThirdPersonGunMode => IsHandEquippable && !FirstPerson && GunMode;
    public virtual bool CanHolster => !MainCameraManager.IsCameraForcedFirstPerson;
    public virtual bool HasUnlimitedAmmo => owner.HasUnlimitedAmmo;
    public virtual bool HasPercentageAmmo => false;
    public virtual bool CanUnequip => true;
    protected virtual bool IsAmmoDepleted => Quantity <= 0 && !HasUnlimitedAmmo;
    public bool IsHolstered { get; private set; }
    public Vector3 Origin => center.position;
    public bool IsInFirstPersonMode => FirstPerson && !IsHolstered;
    public bool IsAmmoEmpty => IsAmmoDepleted;
    public int VariantID { get; set; }
    public bool AbleToFire { get; set; } = true;

    protected PickupItem() { }

    public static GameObject InstantiatePickupItem(AvatarItemType type, int variantId)
    {
        switch (type)
        {
        case AvatarItemType.LaserPointer:
            return Instantiate(PrefabPool.Instance.AvatarItemLaserPointer);
        case AvatarItemType.CenterGun:
            return Instantiate(PrefabPool.Instance.AvatarItemCenterGun);
        case AvatarItemType.ImpulseGun:
            return Instantiate(PrefabPool.Instance.AvatarItemImpulseGun);
        case AvatarItemType.Bazooka:
            return Instantiate(PrefabPool.Instance.AvatarItemBazooka);
        case AvatarItemType.Hand:
            return Instantiate(PrefabPool.Instance.AvatarItemHand);
        case AvatarItemType.RailGun:
            return Instantiate(PrefabPool.Instance.AvatarItemRailGun);
        case AvatarItemType.MeleeWeapon:
            return InstantiateMeleeWeapon(variantId);
        case AvatarItemType.Shotgun:
            return Instantiate(PrefabPool.Instance.AvatarItemShotgun);
        case AvatarItemType.Flamethrower:
            return Instantiate(PrefabPool.Instance.AvatarItemFlamethrower);
        case AvatarItemType.CubeGun:
            return Instantiate(PrefabPool.Instance.AvatarItemCubeGun);
        case AvatarItemType.SixShooter:
            return Instantiate(PrefabPool.Instance.AvatarItemSixShooter);
        case AvatarItemType.DoubleSixShooter:
            return Instantiate(PrefabPool.Instance.AvatarItemDoubleSixShooter);
        case AvatarItemType.CustomGun:
            return Instantiate(PrefabPool.Instance.AvatarItemCustomGun);
        case AvatarItemType.ThrowingStar:
            return Instantiate(PrefabPool.Instance.AvatarItemThrowingStar);
        case AvatarItemType.MultiThrowingStar:
            return Instantiate(PrefabPool.Instance.AvatarItemMultiThrowingStar);
        case AvatarItemType.Costume:
            return Instantiate(PrefabPool.Instance.AvatarItemCostume);
        case AvatarItemType.MouseGun:
            return Instantiate(PrefabPool.Instance.AvatarItemMouseGun);
        case AvatarItemType.CollectTheItemCollectable:
            return Instantiate(PrefabPool.Instance.AvatarItemCollectTheItem);
        case AvatarItemType.GrowthGun:
            return Instantiate(PrefabPool.Instance.AvatarItemGrowthGun);
        case AvatarItemType.SlapGun:
            return Instantiate(PrefabPool.Instance.AvatarItemSlapGun);
        case AvatarItemType.HealRay:
            return Instantiate(PrefabPool.Instance.AvatarItemHealRay);
        default:
            return null;
        }
    }

    public void HolsterPickup(Transform targetHolsterTransform)
    {
        if (!IsHolstered)
        {
            transform.SetParent(targetHolsterTransform, worldPositionStays: false);
            transform.localPosition = holsterTransformOffset.localPosition;
            transform.localRotation = holsterTransformOffset.localRotation;
            transform.localScale = holsterTransformOffset.localScale;
            IsHolstered = true;
            OnHolstered();
        }
    }

    public void UnholsterPickup()
    {
        if (IsHolstered)
        {
            RevertToOriginalTransform();
            IsHolstered = false;
            OnUnholstered();
        }
    }

    public void EnterFirstPersonView(MVCameraBase camera)
    {
        if (!IsHolstered)
        {
            transform.SetParent(camera.transform, worldPositionStays: false);
            transform.localPosition = firstPersonTransform.localPosition;
            transform.localRotation = firstPersonTransform.localRotation;
            transform.localScale = firstPersonTransform.localScale;
        }
    }

    public void EquipToHand(Transform hand)
    {
        if (!IsHolstered)
        {
            transform.SetParent(hand, worldPositionStays: false);
            transform.localPosition = handTransform.localPosition;
            transform.localRotation = handTransform.localRotation;
            transform.localScale = handTransform.localScale;
        }
    }

    public void LeaveFirstPersonView()
    {
        if (!IsHolstered)
        {
            RevertToOriginalTransform();
        }
    }

    private void RevertToOriginalTransform()
    {
        transform.SetParent(originalParent, worldPositionStays: false);
        transform.localPosition = originalPos;
        transform.localRotation = originalRot;
        transform.localScale = originalScale;
    }

    public virtual bool CanFire()
    {
        return true;
    }

    public virtual void TriggerBegin(int instigatorActorNr)
    {
    }

    public virtual void TriggerEnd()
    {
    }

    public virtual void OnStateChanged(Dictionary<object, object> newState)
    {
    }

    public virtual void OnEquip()
    {
        originalParent = transform.parent;
        originalPos = transform.localPosition;
        originalRot = transform.localRotation;
        originalScale = transform.localScale;
    }

    public virtual void OnUnequip()
    {
    }

    public virtual void ResetAmmo()
    {
    }

    public virtual void OnLeaveVehicleWithWeapon()
    {
    }

    public virtual void OnEnterVehicleWithWeapon()
    {
    }

    protected virtual void OnHolstered()
    {
        TriggerEnd();
    }

    protected virtual void OnUnholstered()
    {
    }

    protected virtual int CalculateMaxAmmo(int defaultAmmo)
    {
        if (MVGameControllerBase.Game.LocalPlayer.BoostController.TryGetActiveBoost(BoostType.AmmoIntMultiplier, out var _))
        {
            return defaultAmmo * 2;
        }
        return defaultAmmo;
    }

    public virtual void UpdateWithDirection(Vector3 dir)
    {
        dir.Normalize();
        Vector3 vector = transform.rotation * Vector3.forward;
        Debug.DrawLine(center.position, center.position + vector, Color.red);
        Debug.DrawLine(center.position, center.position + dir, Color.blue);
        Vector3 vector2 = Vector3.Cross(Vector3.up, vector);
        vector2.Normalize();
        Debug.DrawLine(center.position, center.position + vector2, Color.green);
        float num = MathFunctions.SignedAngle(dir, vector, -vector2);
        Quaternion localRotation = Quaternion.Euler(num * 57.29578f, 0f, 0f);
        center.localRotation = localRotation;
    }

    public bool GetAndResetFiredThisFrame()
    {
        bool result = firedThisFrame;
        firedThisFrame = false;
        return result;
    }

    public static GameObject CloneCubeModelInstance(MVCubeModelInstance cmb, bool forceVisible = false)
    {
        GameObject gameObject = new GameObject(cmb.GameObject.name);
        gameObject.transform.localScale = cmb.Transform.localScale;
        foreach (KeyValuePair<IntVector, ChunkInstances.ChunkInstanceVariables> item in cmb.ChunkInstances)
        {
            GameObject chunkInstance = item.Value.gameObject;
            GameObject gameObject2 = Instantiate(chunkInstance);
            if (forceVisible)
            {
                gameObject2.SetActive(value: true);
                gameObject2.GetComponent<MeshRenderer>().enabled = true;
            }
            gameObject2.GetComponent<Renderer>().material = MVGameControllerBase.MaterialLoader.CubeModelMaterial;
            Collider[] componentsInChildren = gameObject2.GetComponentsInChildren<Collider>();
            foreach (Collider collider in componentsInChildren)
            {
                collider.enabled = false;
            }
            gameObject2.transform.parent = gameObject.transform;
            gameObject2.transform.localPosition = chunkInstance.transform.localPosition;
            gameObject2.transform.localRotation = chunkInstance.transform.localRotation;
            gameObject2.transform.localScale = chunkInstance.transform.localScale;
        }
        return gameObject;
    }

    private static GameObject InstantiateMeleeWeapon(int variantId)
    {
        return Instantiate((variantId == 1) ? PrefabPool.Instance.AvatarItemSword : PrefabPool.Instance.AvatarItemMeleeWeapon);
    }
}
