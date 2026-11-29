using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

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
    public void Initialize(Transform rootTransform, InventoryItem invItem, MVWorldObjectClient woPreviewObject, bool draggable) { }
    public void LoadItemPreviewer(Transform rootTransform, InventoryItem item, MVWorldObjectClient woPreviewObject) { }
    private void OnDestroy() { }
    public InventoryItemPreviewer GetPreviewer() { return default; }
    public InventoryItem GetItem() { return default; }
    public void AdditionalItemSettingsPressed() { }
    public void SlotPressed() { }
    private void OnInventoryItemFailedToLoad() { }
    private void AddItemToWorldFromInventory() { }
    private void OnInventoryItemLoaded(object sender, ReceivedItemFromQueryEventArgs e) { }
    private IEnumerator AddToWorldInSeconds(int seconds) { return default; }
    public void ShowPurchasePopUp() { }
    public void Update() { }
}
