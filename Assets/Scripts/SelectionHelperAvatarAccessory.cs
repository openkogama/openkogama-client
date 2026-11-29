using System;
using MV.Common;
using UnityEngine;

public class SelectionHelperAvatarAccessory : MonoBehaviour
{
    private AvatarAccessory avatarAccessory;
    private AccessorySlotType slot;
    private int avatarBodyWoID;
    [HideInInspector]
    [SerializeField]
    private int streamingAssetsId;

    public AvatarAccessory AvatarAccessory { get => default; }
    public AccessorySlotType Slot { get => default; }
    public int AvatarBodyWoID { get => default; }
    public int StreamingAssetsId { get => default; }

    public SelectionHelperAvatarAccessory() { }

    public void Init(AvatarAccessory avatarAccessory, AccessorySlotType slot, int avatarBodyWoID, int accessoryStreamingAssetsId) { }
    public override string ToString() { return default; }
}
