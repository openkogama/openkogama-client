using System;
using Assets.Scripts.WorldObjectTypes.MeleeWeapon;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using UnityEngine;
using WorldObjectInteractionSystem.UseSystem;

public class MVPickupItemBase : MVLogicObject, IPickupStateHandler, IUpdatecontrollerSubscriberUpdate
{
    public const string ItemDataKey = "itemData";
    public const string ItemTypeKey = "itemType";
    public const string VariantIdKey = "variantId";
    public const float PickupRotationSpeed = 68f;
    private const UseGUIResult PurchaseOptions = UseGUIResult.CanAfford | UseGUIResult.CannotAfford;
    protected UseInteractor useInteractor;
    protected int pickupVariantId;
    protected AvatarItemType pickupItemType;
    private readonly MVWorldObjectDocumentationType documentationType;
    private bool canPickUp = true;
    private List<int> instigatorsInTrigger = new List<int>();
    private static readonly Dictionary<AvatarItemType, MVWorldObjectDocumentationType> avatarItemToToinventoryItemDescrip = new Dictionary<AvatarItemType, MVWorldObjectDocumentationType>
    {
        { AvatarItemType.Health, MVWorldObjectDocumentationType.HealthPack },
        { AvatarItemType.CenterGun, MVWorldObjectDocumentationType.Centergun },
        { AvatarItemType.ImpulseGun, MVWorldObjectDocumentationType.ImpulseGun },
        { AvatarItemType.Bazooka, MVWorldObjectDocumentationType.Bazooka },
        { AvatarItemType.RailGun, MVWorldObjectDocumentationType.Railgun },
        { AvatarItemType.MeleeWeapon, MVWorldObjectDocumentationType.MeleeWeapon },
        { AvatarItemType.Mutant, MVWorldObjectDocumentationType.Mutant },
        { AvatarItemType.Flamethrower, MVWorldObjectDocumentationType.Flamethrower },
        { AvatarItemType.Shotgun, MVWorldObjectDocumentationType.Shotgun },
        { AvatarItemType.GrowthPack, MVWorldObjectDocumentationType.GrowthPill },
        { AvatarItemType.MousePack, MVWorldObjectDocumentationType.MousePill },
        { AvatarItemType.MouseGun, MVWorldObjectDocumentationType.MouseGun },
        { AvatarItemType.ThrowingStar, MVWorldObjectDocumentationType.ThrowingStar },
        { AvatarItemType.MultiThrowingStar, MVWorldObjectDocumentationType.MultiThrowingStar },
        { AvatarItemType.CubeGun, MVWorldObjectDocumentationType.CubeGun },
        { AvatarItemType.DoubleSixShooter, MVWorldObjectDocumentationType.DoubleSixShooter },
        { AvatarItemType.GrowthGun, MVWorldObjectDocumentationType.GrowthGun },
        { AvatarItemType.SixShooter, MVWorldObjectDocumentationType.SixShooter },
        { AvatarItemType.NinjaRun, MVWorldObjectDocumentationType.NinjaRun },
        { AvatarItemType.HealRay, MVWorldObjectDocumentationType.HealRay }
    };

    protected override bool HasVisualsInPlaymode => true;
    public AvatarItemType Type => pickupItemType;
    public int VariantID => pickupVariantId;

    public Dictionary<object, object> ItemData
    {
        get
        {
            if (Data.ContainsKey("itemData"))
            {
                return (Dictionary<object, object>)Data["itemData"];
            }
            return null;
        }
    }

    public MVPickupItemBaseObject BaseObject { get; protected set; }
    public override MVWorldObjectDocumentationType DocumentationType => documentationType;

    public MVPickupItemBase(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
        : base(data, GetPickupPrefabName(data), worldObjects)
    {
        BaseObject = (MVPickupItemBaseObject)component;
        Dictionary<object, object> dictionary = (Dictionary<object, object>)data[WorldObjectDataParameters.Data];
        pickupItemType = (AvatarItemType)dictionary["itemType"];
        interactionFlags |= InteractionFlags.CanUseGameCoins;
        interactionFlags |= InteractionFlags.CanUseLevel;
        interactionFlags |= InteractionFlags.CanUseGameRank;
        interactionFlags |= InteractionFlags.CanUseRewardedAd;
        documentationType = (avatarItemToToinventoryItemDescrip.ContainsKey(pickupItemType) ? avatarItemToToinventoryItemDescrip[pickupItemType] : MVWorldObjectDocumentationType.Missing);
    }

    private static ObjectPrefab GetPickupPrefabName(Dictionary<object, object> data)
    {
        Dictionary<object, object> dictionary = (Dictionary<object, object>)data[WorldObjectDataParameters.Data];
        return PrefabPool.GetPickupPrefab((AvatarItemType)dictionary["itemType"], (int)data[WorldObjectDataParameters.ItemId]).prefabObject;
    }

    private void SetupUseInteractor()
    {
        useInteractor = new UseInteractor(this, BaseObject.useInteractionRotator, reset: false, BaseObject.TriggerBoxEvents.Collider, DoPickup, CheckCanUse);
        useInteractor.AddRequirement(new GameCoinLogic(BaseObject.useInteractionRotator));
        useInteractor.AddRequirement(new LevelBasedUseRequirement(BaseObject.useInteractionRotator));
        useInteractor.AddRequirement(new GameRankRequirement(BaseObject.useInteractionRotator, this, hasUseButtonWhenFree: false));
        useInteractor.AddRequirement(new RewardedAdRequirement(BaseObject.useInteractionRotator));
        AddExtraUseRequirements(BaseObject.useInteractionRotator, useInteractor);
        BaseObject.TriggerBoxEvents.TriggerEnter += useInteractor.TriggerBoxEvents_TriggerEnter;
        BaseObject.TriggerBoxEvents.TriggerExit += useInteractor.TriggerBoxEvents_TriggerExit;
    }
    protected virtual void AddExtraUseRequirements(GameObject root, UseInteractor ui) { }
    public override void Initialize()
    {
        SetupUseInteractor();
        OnDataUpdate();
        useInteractor.UpdateData(Data);
        base.Initialize();
        BaseObject.PickupItem.pickupObject.AddComponent<RotateLocal>().rotationSpeed = 68f;
        SetupCulling(BaseObject.PickupItem.pickupObject);
        cullingSubscriberBase.DistanceBandIndex = 2;
        UpdateController.AddUpdateObject(this, UpdatePriority.UPDATEBUCKET_STANDARD);
        BaseObject.TriggerBoxEvents.TriggerEnter += triggerBoxEvents_TriggerEnter;
        BaseObject.TriggerBoxEvents.TriggerExit += triggerBoxEvents_TriggerExit;
        if (PrefabPool.PickupPrefabLUT[Type].equipableType == AvatarEquipableType.Weapon)
        {
            MVGameControllerBase.Game.LocalPlayer.BoostController.AllowBoost(BoostType.AmmoIntMultiplier, allowed: true);
        }
    }

    public override void Destroy()
    {
        BaseObject.TriggerBoxEvents.TriggerEnter -= triggerBoxEvents_TriggerEnter;
        BaseObject.TriggerBoxEvents.TriggerExit -= triggerBoxEvents_TriggerExit;
        if (useInteractor != null)
        {
            BaseObject.TriggerBoxEvents.TriggerEnter -= useInteractor.TriggerBoxEvents_TriggerEnter;
            BaseObject.TriggerBoxEvents.TriggerExit -= useInteractor.TriggerBoxEvents_TriggerExit;
            useInteractor.OnDestroy(Data);
            useInteractor = null;
        }
        UpdateController.RemoveUpdateObject(this);
        base.Destroy();
    }

    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position)
    {
        Vector3 one = Vector3.one;
        one *= 2f;
        return SharedCubeFunctions.GetClosestGridPoint(position, gameObject.transform.rotation, gridSize, one);
    }

    public override void InitializeInventory()
    {
        base.InitializeInventory();
        gameObject.transform.Find("Cube").gameObject.SetActive(value: false);
    }

    public override void OnDataUpdate()
    {
        if (Data.ContainsKey("variantId"))
        {
            pickupVariantId = (int)Data["variantId"];
            Debug.Log("*** Update variant id " + pickupVariantId);
        }
        if (Data.ContainsKey("itemType"))
        {
            pickupItemType = (AvatarItemType)Data["itemType"];
        }
        useInteractor.UpdateData(Data);
    }

    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e)
    {
        if (e.instigatorWOID != -1)
        {
            instigatorsInTrigger.Add(e.instigatorWOID);
        }
    }

    private void triggerBoxEvents_TriggerExit(object sender, TriggerEventArgs e)
    {
        MVGameControllerBase.OperationRequests.TriggerBoxExit(Id, e.instigatorWOID);
        instigatorsInTrigger.Remove(e.instigatorWOID);
    }

    protected bool CheckCanUse(int woId, MVInteractableBase avatarInteractable)
    {
        if (avatarInteractable.HasModifierEffect(AvatarModifierEffect.DisablePickups) || avatarInteractable.HasModifierEffect(AvatarModifierEffect.DisableWeapons))
        {
            return false;
        }
        if (!canPickUp)
        {
            return false;
        }
        woId = MVGameControllerBase.WOCM.GetWoIDWithLocalOwnerHighestInHierarchy(woId);
        if (ShouldDoAutoPickup(woId))
        {
            return false;
        }
        return true;
    }

    protected virtual bool CheckCanUse()
    {
        return true;
    }

    protected bool DoPickup(int instigatorWOID)
    {
        if (MVGameControllerBase.Game.PlayerController.IsEnteringVehicle)
        {
            return false;
        }
        MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(instigatorWOID);
        if (worldObjectClient.GameObject.GetComponent<MVInteractableBase>().HasModifierEffect(AvatarModifierEffect.DisablePickups))
        {
            return false;
        }
        MVEquipable mVEquipable = worldObjectClient.GameObject.GetComponent<MVEquipable>();
        if (mVEquipable != null)
        {
            EquipableData pickupPrefab = PrefabPool.GetPickupPrefab(Type, itemId);
            int variantID = (MeleeWeaponData.IsLegacySword(itemId) ? 1 : VariantID);
            if (mVEquipable.Equip(Type, pickupPrefab.equipableType, ItemData, variantID))
            {
                MVGameControllerBase.OperationRequests.TriggerBoxEnter(Id, instigatorWOID);
                canPickUp = false;
                return true;
            }
        }
        return false;
    }

    public void HandleStateChange(PickupItemState state)
    {
        switch (state)
        {
        case PickupItemState.Listening:
            canPickUp = true;
            BaseObject.PickupItem.GreyIn();
            BaseObject.TriggerBoxEvents.Collider.enabled = true;
            break;
        case PickupItemState.Pickup:
            BaseObject.PickupItem.GreyOut();
            if ((bool)BaseObject.AudioSource)
            {
                BaseObject.AudioSource.Play();
            }
            canPickUp = false;
            BaseObject.TriggerBoxEvents.Collider.enabled = false;
            break;
        }
    }

    private bool ShouldDoAutoPickup(int instigator)
    {
        MVPickupOwner pickupOwner = null;
        bool flag = false;
        if (TryGetPickupOwner(instigator, out pickupOwner))
        {
            flag = IsSameWeapon(pickupOwner.CurrentItem);
            if (!flag && pickupOwner.CurrentItem.Type != AvatarItemType.Hand)
            {
                return false;
            }
        }
        UseGUIResult useGUIResult = useInteractor.EvaluateRequirementsUsability();
        if ((useGUIResult & (UseGUIResult.CanAfford | UseGUIResult.CannotAfford)) != 0 && ((useInteractor.GetGUIShowOptions() & ShowUseOption.UsingGameCoins) != 0 || (useGUIResult & UseGUIResult.CannotAfford) != 0 || !flag))
        {
            return false;
        }
        return true;
    }

    private bool TryGetPickupOwner(int instigator, out MVPickupOwner pickupOwner)
    {
        pickupOwner = null;
        if (PrefabPool.PickupPrefabLUT[Type].equipableType != AvatarEquipableType.Weapon)
        {
            return false;
        }
        int woIDWithLocalOwnerHighestInHierarchy = MVGameControllerBase.WOCM.GetWoIDWithLocalOwnerHighestInHierarchy(instigator);
        MVWorldObjectClient worldObjectClient = MVGameControllerBase.WOCM.GetWorldObjectClient(woIDWithLocalOwnerHighestInHierarchy);
        if (worldObjectClient != null)
        {
            pickupOwner = worldObjectClient.GameObject.GetComponent<MVPickupOwner>();
            if (pickupOwner != null && !(pickupOwner is VehiclePickupOwner) && pickupOwner.CurrentItem != null)
            {
                return true;
            }
        }
        return false;
    }

    protected virtual bool IsSameWeapon(PickupItem pickupItem)
    {
        return pickupItem.Type == pickupItemType;
    }

    void IUpdatecontrollerSubscriberUpdate.UpdateControllerUpdate()
    {
        if (!canPickUp)
        {
            return;
        }
        for (int num = instigatorsInTrigger.Count - 1; num >= 0; num--)
        {
            if (MVGameControllerBase.WOCM.GetWorldObjectClient(instigatorsInTrigger[num]) == null)
            {
                instigatorsInTrigger.RemoveAt(num);
            }
            else if (ShouldDoAutoPickup(instigatorsInTrigger[num]))
            {
                DoPickup(instigatorsInTrigger[num]);
            }
        }
    }
}
