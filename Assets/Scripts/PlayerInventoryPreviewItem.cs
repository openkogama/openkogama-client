using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class PlayerInventoryPreviewItem : MonoBehaviour
{
    [SerializeField]
    private RawImage previewImage;
    [SerializeField]
    private int previewWidth;
    [SerializeField]
    private int previewHeight;
    [SerializeField]
    private InventoryItemDragHandler dragHandler;
    [SerializeField]
    private PlayerInventoryItemManager itemManagerPrefab;
    [SerializeField]
    private InventoryItemMetaData metaData;
    [SerializeField]
    private InventoryItemPreviewer objectPreviewerPrefab;
    [SerializeField]
    private InventoryItemPreview itemPreviewerPrefab;
    [SerializeField]
    private InventoryItemCubeModelHandler itemPreviewerCubeModelPrefab;
    [SerializeField]
    private ToolTip toolTip;
    [SerializeField]
    private GameObject padLock;
    [SerializeField]
    private ItemPurchasePopup popup;
    [SerializeField]
    private UnityEngine.UI.Text text;
    [SerializeField]
    private Texture noImageTexture;
    [SerializeField]
    private Image loadingWheel;
    private InventoryItem item;
    private InventoryItemPreviewer objectPreviewer;
    private bool initialized;
    private bool hasItemPreviewer;
    private bool requiresUnlocking;
    public MVWorldObjectDocumentationType DocumentationType;

    public PlayerInventoryPreviewItem() { }

    public void Initialize(Transform rootTransform, InventoryItem invItem, bool draggable, bool done) { }
    private IEnumerator DownloadImage(string url) { return default; }

    public void Initialize(Transform rootTransform, InventoryItem item, MVWorldObjectClient woPreviewObject, bool draggable)
    {
        item.ApplyLocalDescriptionOverride(woPreviewObject.DocumentationType);
        DocumentationType = woPreviewObject.DocumentationType;
        toolTip.SetText(item.name);
        dragHandler.enabled = draggable;
        this.item = item;
        metaData.Initialize(item.slotPosition);
        objectPreviewer = Object.Instantiate(objectPreviewerPrefab);
        Vector3 previewPosition = new Vector3(100f, 100f, 10f * (float)item.slotPosition);
        Vector3 cameraOffset = new Vector3(0f, 0f, 0f);
        if (InventoryItem.localItemDescriptionOverride.ContainsKey(woPreviewObject.DocumentationType))
        {
            cameraOffset = InventoryItem.localItemDescriptionOverride[woPreviewObject.DocumentationType].CameraPreviewerOffset;
        }
        objectPreviewer.Initialize(previewWidth, previewHeight, CameraClearFlags.Color, woPreviewObject.PreviewLayerMask, cameraOffset, rootTransform, previewPosition, item.name, woPreviewObject, woPreviewObject.GameObject);
        previewImage.texture = objectPreviewer.PreviewTexture;
        initialized = true;
    }

    public void LoadItemPreviewer(Transform rootTransform, InventoryItem item, MVWorldObjectClient woPreviewObject) { }

    private void OnDestroy()
    {
        Object.Destroy(objectPreviewer);
    }

    public InventoryItemPreviewer GetPreviewer()
    {
        return objectPreviewer;
    }

    public InventoryItem GetItem()
    {
        return item;
    }

    public void AdditionalItemSettingsPressed() { }

    public void SlotPressed()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Pop();
        });
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IAddItemFromInventory x, BaseEventData y) =>
        {
            x.OnAddItemFromInventory(item);
        });
    }

    private void OnInventoryItemFailedToLoad() { }
    private void AddItemToWorldFromInventory() { }
    private void OnInventoryItemLoaded(object sender, ReceivedItemFromQueryEventArgs e) { }
    private IEnumerator AddToWorldInSeconds(int seconds) { return default; }
    public void ShowPurchasePopUp() { }

    public void Update()
    {
        if (initialized)
        {
            objectPreviewer.UpdateRotation();
        }
    }
}
