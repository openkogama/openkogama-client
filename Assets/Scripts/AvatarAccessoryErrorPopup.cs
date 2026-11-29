using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AvatarAccessoryErrorPopup : MonoBehaviour
{
    [SerializeField]
    private StreamedSpriteToImageManual preview;
    [SerializeField]
    private AccessoryItemBackground itemBackground;
    [SerializeField]
    private UnityEngine.UI.Text header;
    [SerializeField]
    private UnityEngine.UI.Text buttonText;
    [SerializeField]
    private GameObject loadingWheel;
    [SerializeField]
    private GameObject emptyFrame;
    private UnityAction<bool> resultCallback;

    public AvatarAccessoryErrorPopup() { }

    public void Initialize(UnityAction<bool> resultCallback, string previewImageUrl, AccessoryDataClient accessoryData, string header, string buttonText) { }
    public void OnButtonPressed(bool confirmed) { }
    private void OnPreviewImageDownLoaded() { }
}
