using System;
using System.Collections;
using System.Collections.Generic;
using UGUI.Desktop.Scripts.EditMode.Inventories;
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

    public void Initialize(Transform rootTransform, InventoryItem invItem, bool draggable, bool done)
    {
        item = invItem;
        toolTip.SetText(invItem.name);
        dragHandler.enabled = draggable;
        text.text = "slot=" + item.slotPosition + ", default=" + item.isDefaultInvItem + ", purchased=" + item.purchased + ", gold=" + item.priceGold;
        requiresUnlocking = !item.purchased && !item.isDefaultInvItem && item.priceGold > 0;
        padLock.SetActive(requiresUnlocking);
        metaData.Initialize(invItem.slotPosition);
        if (done)
        {
            if (invItem.imagePath == null)
            {
                previewImage.texture = noImageTexture;
            }
            else
            {
                loadingWheel.gameObject.SetActive(true);
                StartCoroutine(DownloadImage(MVGameControllerBase.StaticAssetsConfig.url + invItem.imagePath));
            }
        }
        initialized = done;
    }

    private IEnumerator DownloadImage(string url)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Could not download image: " + url);
            previewImage.texture = noImageTexture;
        }
        else
        {
            previewImage.texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
        }
        loadingWheel.gameObject.SetActive(false);
    }

    public void Initialize(Transform rootTransform, InventoryItem invItem, MVWorldObjectClient woPreviewObject, bool draggable)
    {
        Initialize(rootTransform, invItem, draggable, false);
        LoadItemPreviewer(rootTransform, invItem, woPreviewObject);
    }

    public void LoadItemPreviewer(Transform rootTransform, InventoryItem item, MVWorldObjectClient woPreviewObject)
    {
        item.ApplyLocalDescriptionOverride(woPreviewObject.DocumentationType);
        toolTip.SetText(item.name);
        DocumentationType = woPreviewObject.DocumentationType;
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
        hasItemPreviewer = true;
    }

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

    public void AdditionalItemSettingsPressed()
    {
        InventoryItemPreview itemPreviewer = null;
        if (item.resellable && !item.isDefaultInvItem)
        {
            if (item.itemCategoryID != 1)
            {
                int num = MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.CountInventoryItemsWithOriginalID(item);
                if (num > 1)
                {
                    itemPreviewer = Object.Instantiate(itemPreviewerCubeModelPrefab);
                }
            }
            else
            {
                itemPreviewer = Object.Instantiate(itemPreviewerCubeModelPrefab);
            }
        }
        if (itemPreviewer == null)
        {
            itemPreviewer = Object.Instantiate(itemPreviewerPrefab);
        }
        itemPreviewer.Initialize(item, previewImage);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(UIGroupFlags.InventoryUISubMenu);
        });
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(itemPreviewer.gameObject, UIPushOption.Blocking, null, UIGroupFlags.InventoryUISubMenu);
        });
    }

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

    private void OnInventoryItemFailedToLoad()
    {
        MVGameControllerBase.Game.ReceivedItemFromQuery -= OnInventoryItemLoaded;
        PlayerShopInventoryRepository playerShopInventoryRepository = MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository;
        playerShopInventoryRepository.OnFailedToLoadItem = (Action)Delegate.Remove(playerShopInventoryRepository.OnFailedToLoadItem, new Action(OnInventoryItemFailedToLoad));
        loadingWheel.gameObject.SetActive(false);
        MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.ItemLoadingTick = float.MinValue;
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IModalPopupCreator x, BaseEventData y) =>
        {
            x.Create(TM._("The item could not be loaded, please try again later"), TM._("Failed to load item"));
        });
    }

    private void AddItemToWorldFromInventory()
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

    private void OnInventoryItemLoaded(object sender, ReceivedItemFromQueryEventArgs e)
    {
        MVGameControllerBase.Game.ReceivedItemFromQuery -= OnInventoryItemLoaded;
        PlayerShopInventoryRepository playerShopInventoryRepository = MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository;
        playerShopInventoryRepository.OnFailedToLoadItem = (Action)Delegate.Remove(playerShopInventoryRepository.OnFailedToLoadItem, new Action(OnInventoryItemFailedToLoad));
        item.data = e.KoGaMaData.ToArray();
        MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.UpdateItemData(item.itemID, item.itemCategoryID, item.data);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IPlayerInventory x, BaseEventData y) =>
        {
            x.ItemDataLoaded(this, item);
        });
        StartCoroutine(AddToWorldInSeconds(1));
    }

    private IEnumerator AddToWorldInSeconds(int seconds)
    {
        yield return new WaitForSeconds(seconds);
        MVGameControllerBase.EditModeUI.PlayerShopInventoryRepository.ItemLoadingTick = float.MinValue;
        AddItemToWorldFromInventory();
    }

    public void ShowPurchasePopUp()
    {
        ItemPurchasePopup purchasePopup = Object.Instantiate(popup);
        purchasePopup.Initialize(previewImage, item);
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(UIGroupFlags.InventoryUISubMenu);
        });
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(purchasePopup.gameObject, UIPushOption.Blocking, null, UIGroupFlags.InventoryUISubMenu);
        });
    }

    public void Update()
    {
        if (initialized)
        {
            objectPreviewer.UpdateRotation();
        }
    }
}
