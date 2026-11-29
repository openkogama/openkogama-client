using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AvatarAccessorySuccesPopup : MonoBehaviour
{
    [SerializeField]
    private RawImage preview;
    [SerializeField]
    private AccessoryItemBackground itemBackground;
    private UnityAction resultCallback;

    public AvatarAccessorySuccesPopup() { }

    public void Initialize(UnityAction resultCallback, Texture previewImage, AccessoryDataClient accessoryData) { }
    public void OnButtonPressed() { }
}
