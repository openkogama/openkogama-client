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

    public void Initialize(UnityAction<bool> resultCallback, string previewImageUrl, AccessoryDataClient accessoryData, string header, string buttonText)
    {
        this.buttonText.text = buttonText;
        this.header.text = header;
        loadingWheel.SetActive(value: true);
        preview.gameObject.SetActive(value: false);
        preview.Download(previewImageUrl, OnPreviewImageDownLoaded);
        this.resultCallback = resultCallback;
        itemBackground.Initialize(accessoryData);
    }

    public void OnButtonPressed(bool confirmed)
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Pop();
        });
        if (resultCallback != null)
        {
            resultCallback(confirmed);
        }
    }

    private void OnPreviewImageDownLoaded()
    {
        loadingWheel.SetActive(value: false);
        emptyFrame.SetActive(value: false);
        preview.gameObject.SetActive(value: true);
    }
}
