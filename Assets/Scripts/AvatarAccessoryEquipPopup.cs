using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class AvatarAccessoryEquipPopup : MonoBehaviour, IEventSystemHandler
{
    [SerializeField]
    private StreamedSpriteToImageManual preview;
    [SerializeField]
    private AccessoryItemBackground itemBackground;
    [SerializeField]
    private GameObject loadingWheel;
    [SerializeField]
    private GameObject emptyFrame;
    private UnityAction resultCallback;
    private AccessoryDataClient accessoryDataClient;
    private float accessoryOffset;
    private float accessoryScale;

    public AvatarAccessoryEquipPopup() { }

    public void Initialize(UnityAction resultCallback, string previewImageUrl, AccessoryDataClient accessoryData, float accessoryOffset, float accessoryScale) { }
    public void Equip() { }
    public void DontEquip() { }
    private void OnPreviewImageDownLoaded() { }
}
