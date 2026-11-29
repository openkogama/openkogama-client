using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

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
    private bool canPickUp;
    private readonly List<int> instigatorsInTrigger;
    private static readonly Dictionary<AvatarItemType, MVWorldObjectDocumentationType> avatarItemToToinventoryItemDescrip;

    protected override bool HasVisualsInPlaymode { get => default; }
    public AvatarItemType Type { get => default; }
    public int VariantID { get => default; }
    public Dictionary<object, object> ItemData { get => default; }
    public MVPickupItemBaseObject BaseObject { get; protected set; }
    public override MVWorldObjectDocumentationType DocumentationType { get => default; }

    public MVPickupItemBase(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }
    static MVPickupItemBase() { }

    private static ObjectPrefab GetPickupPrefabName(Dictionary<object, object> data) { return default; }
    private void SetupUseInteractor() { }
    protected virtual void AddExtraUseRequirements(GameObject root, UseInteractor ui) { }
    public override void Initialize() { }
    public override void Destroy() { }
    public override Vector3 GetClosestGridPoint(float gridSize, Vector3 position) { return default; }
    public override void InitializeInventory() { }
    public override void OnDataUpdate() { }
    private void triggerBoxEvents_TriggerEnter(object sender, TriggerEventArgs e) { }
    private void triggerBoxEvents_TriggerExit(object sender, TriggerEventArgs e) { }
    protected bool CheckCanUse(int woId, MVInteractableBase avatarInteractable) { return default; }
    protected virtual bool CheckCanUse() { return default; }
    protected bool DoPickup(int instigatorWOID) { return default; }
    public void HandleStateChange(PickupItemState state) { }
    private bool ShouldDoAutoPickup(int instigator) { return default; }
    private bool TryGetPickupOwner(int instigator, out MVPickupOwner pickupOwner) { pickupOwner = default; return default; }
    protected virtual bool IsSameWeapon(PickupItem pickupItem) { return default; }
    void IUpdatecontrollerSubscriberUpdate.UpdateControllerUpdate() { }
}
