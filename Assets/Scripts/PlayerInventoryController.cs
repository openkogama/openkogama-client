using System;
using System.Collections.Generic;
using MV.WorldObject;
using UGUI.Desktop.Scripts.EditMode.Inventories;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class PlayerInventoryController : MonoBehaviour, IPlayerInventory
{
    [SerializeField]
    private InventoryController inventoryControllerPrefab;
    [SerializeField]
    private int numberOfSlotsPrPage;
    [SerializeField]
    private PlayerInventoryPreviewItem previewItemPrefab;
    private Transform previewRootTransform;
    private Transform tempPreviewRoot;
    private InventoryController inventoryController;
    private int selectedTab = 1;
    private readonly Dictionary<int, TabState> tabs = new Dictionary<int, TabState>();
    private readonly Dictionary<int, string> tabsNonLocalized = new Dictionary<int, string>();
    private readonly List<MVWorldObjectClient> previewedObjects = new List<MVWorldObjectClient>();
    private PlayerShopInventoryRepository repository;
    private List<InventoryItem> items = new List<InventoryItem>();
    private List<InventoryItem> itemsWithData = new List<InventoryItem>();
    private PlayerInventoryPreviewItem draggedPreviewItem;
    private MVWorldObjectClient worldObjectDataCopy;
    private InventoryItemPreviewer draggedPreview;

    public PlayerInventoryController() { }

    public void Initialize() { }

    private void InventoryChanged()
    {
        UpdatePageCount();
        UpdateContent();
    }

    private void UpdatePageCount() { }
    private static bool UsingDragAndDrop(InventoryCategoryType categoryType) { return default; }
    public void Activate(UIPushOption options) { }
    public void OpenTab(UIPushOption options, int categoryId) { }
    public void OpenPage(UIPushOption options, int categoryId, int slotPosition) { }
    public void ActivateAtCategoryWithSlot(UIPushOption options, int categoryId, int slotPosition) { }
    private void OnPop() { }

    private void TabSelected(int tab)
    {
        if (tab != selectedTab)
        {
            selectedTab = tab;
            UpdateContent();
        }
    }

    private void PageTurned(int dir)
    {
        if (tabs[selectedTab].UpdatePage(dir))
        {
            if (tempPreviewRoot != null)
            {
                UnityEngine.Object.Destroy(tempPreviewRoot.gameObject);
            }
            tempPreviewRoot = new GameObject("temp Root - PlayerInventory").transform;
            if (InventoryItemDragHandler.Dragging)
            {
                PreserveDraggedItemAcrossPages();
            }
            UpdateContent();
        }
    }

    private void PreserveDraggedItemAcrossPages()
    {
        worldObjectDataCopy = GetWorldObjectFromItemData(draggedPreviewItem.GetItem());
        draggedPreview = draggedPreviewItem.GetPreviewer();
        for (int i = 0; i < previewedObjects.Count; i++)
        {
            if (previewedObjects[i].GameObjectID == draggedPreview.PreviewGameObject.GetInstanceID())
            {
                previewedObjects[i].Transform.SetParent(tempPreviewRoot);
                draggedPreview.previewCam.transform.SetParent(tempPreviewRoot);
                MVWorldObjectClient.DestroyRecursive(worldObjectDataCopy);
                worldObjectDataCopy = previewedObjects[i];
                previewedObjects.RemoveAt(i);
                return;
            }
        }
        MVWorldObjectClient.DestroyRecursive(worldObjectDataCopy);
    }

    public void UpdateContent() { }
    private void UpdateSlotsWithDragAndDrop(TabState tabState) { }
    private void UpdateSlots(TabState tabState) { }
    private void SlotChanged(int from, int to) { }

    private static MVWorldObjectClient GetWorldObjectFromItemData(InventoryItem item)
    {
        byte[] data = item.data;
        BytePacker koGaMaData = new BytePacker(data);
        KoGaMaPackageClient koGaMaPackageClient = new KoGaMaPackageClient(koGaMaData, readRuntimeValues: false);
        koGaMaPackageClient.InventoryInitialize();
        return koGaMaPackageClient.worldObjects[koGaMaPackageClient.worldObjectRoot];
    }

    public void SetCurrentDragTarget(GameObject draggingGameObject)
    {
        draggedPreviewItem = draggingGameObject.GetComponent<PlayerInventoryPreviewItem>();
    }

    public void DragFailed()
    {
        draggedPreviewItem = null;
        UpdateContent();
    }

    public void ItemDataLoaded(PlayerInventoryPreviewItem itemPreview, InventoryItem inventoryItem)
    {
        MVWorldObjectClient worldObjectFromItemData = GetWorldObjectFromItemData(inventoryItem);
        previewedObjects.Add(worldObjectFromItemData);
        itemPreview.LoadItemPreviewer(previewRootTransform, inventoryItem, worldObjectFromItemData);
    }
}
