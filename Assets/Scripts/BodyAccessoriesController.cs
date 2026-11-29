using System;
using System.Collections.Generic;
using Assets.Scripts.WorldObjectTypes.Avatar.Accessories;
using MV.Common;
using UnityEngine;

public class BodyAccessoriesController
{
    private static Dictionary<AccessorySlotType, string> slotBoneNameMap;
    private static Dictionary<AccessorySlotType, Vector3> slotBoneOffset;
    private bool accessoryMoveOverride;
    private Dictionary<AccessorySlotType, AvatarAccessory> accessoryMap;
    private AccessoryLoader accessoryLoader;
    private Dictionary<object, object> accessoryData;
    private BodyData bodyData;
    private int bodyWoId;
    private bool accessoriesVisible;

    public Dictionary<object, object> AccessoryData { get => default; }
    public bool AccessoryMoveOverride { get => default; set { } }

    public BodyAccessoriesController(int bodyWoId, BodyData bodyData, Dictionary<object, object> accessoryData, bool isVisible) { }
    static BodyAccessoriesController() { }

    public float GetOffset(AccessorySlotType accessorySlot) { return default; }
    public float GetScale(AccessorySlotType accessorySlot) { return default; }
    public bool IsAccessoryEquipped(int streamingAssetId) { return default; }
    public void Destroy() { }
    public Vector3 GetSlotPosition(AccessorySlotType slot, Vector3 offset) { return default; }
    private bool AttachAccessory(AvatarAccessory acc, AccessorySlotType slot, float offset, float scale) { return default; }
    private Transform GetSlotTransform(AccessorySlotType slot) { return default; }
    public void UpdateAccessoryVisibility(bool visible) { }
    public void ApplySizeChange(float size, AccessorySlotType slot) { }
    public void ApplyAccessoryOffset(float yOffset, AccessorySlotType slot) { }
    public void RefreshAccessories(Dictionary<object, object> accessoryData) { }
    private void UpdateScale(AccessorySlotType slot, float scale) { }
    private void UpdateOffset(AccessorySlotType slot, float offset) { }
    private void DestroyAccessory(AccessorySlotType slot) { }
    private bool IsAccessoryInWoData(AvatarAccessory avatarAccessory) { return default; }
    private void LoadedAccessoryCallback(AvatarAccessory accessory, AccessorySlotType slot) { }
    public bool IsAccessorySlotOccupied(AccessorySlotType accessorySlotType) { return default; }
    private bool AccessoryShouldBeSelecable(AvatarAccessory accessory) { return default; }
    private void MakeAccessorySelectable(AvatarAccessory accessory, AccessorySlotType accessorySlot) { }
}
