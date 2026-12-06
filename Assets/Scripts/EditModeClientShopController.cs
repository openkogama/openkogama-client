using System;
using System.Collections.Generic;
using MV.WorldObject;
using UGUI.Desktop.Scripts.EditMode.Inventories;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class EditModeClientShopController : MonoBehaviour, IPurchaseClientShopItem, IOpenClientShop, IHighLightClientShopItem, IOpenClientShopTab, IOpenClientShopPage
{
    [SerializeField]
    private InventoryController inventoryControllerPrefab;
    [SerializeField]
    private int numberOfSlotsPrPage;
    [SerializeField]
    private EditModeClientShopItem previewItemPrefab;
    private Transform previewRootTransform;
    private InventoryController inventoryController;
    private int selectedTab = 1;
    private readonly Dictionary<int, TabState> tabs = new Dictionary<int, TabState>();
    private readonly Dictionary<int, string> tabsNonLocalized = new Dictionary<int, string>();
    private readonly List<MVWorldObjectClient> previewedObjects = new List<MVWorldObjectClient>();
    private PlayerShopInventoryRepository playerShopInventoryRepository;
    private EditModeRepositoryController repositoryController;

    public EditModeClientShopController() { }

    public void Initialize(EditModeRepositoryController repositoryController) { }

    public void Activate(UIPushOption pushOption)
    {
        if (this.inventoryController != null)
        {
            return;
        }
        this.inventoryController = UnityEngine.Object.Instantiate(inventoryControllerPrefab);
        InventoryController inventoryController = this.inventoryController;
        inventoryController.OnTabSelected = (UnityAction<int>)Delegate.Combine(inventoryController.OnTabSelected, new UnityAction<int>(TabSelected));
        InventoryController inventoryController2 = this.inventoryController;
        inventoryController2.OnPageTurned = (UnityAction<int>)Delegate.Combine(inventoryController2.OnPageTurned, new UnityAction<int>(PageTurned));
        this.inventoryController.Initialize(numberOfSlotsPrPage);
        foreach (KeyValuePair<int, TabState> tab in tabs)
        {
            this.inventoryController.AddTab(tab.Key, tab.Value.name);
        }
        UpdateContent();
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack handler, BaseEventData data) =>
        {
            handler.PopGroups(UIGroupFlags.InventoryUI | UIGroupFlags.InventoryUISubMenu);
        });
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(this.inventoryController.gameObject, pushOption, OnPop, UIGroupFlags.InventoryUI);
        });
    }

    private void OnPop()
    {
        if (previewRootTransform != null)
        {
            UnityEngine.Object.Destroy(previewRootTransform.gameObject);
        }
        previewRootTransform = null;
        for (int i = 0; i < previewedObjects.Count; i++)
        {
            MVWorldObjectClient.DestroyRecursive(previewedObjects[i]);
        }
        previewedObjects.Clear();
    }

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
            UpdateContent();
        }
    }

    private void UpdateContent() { }

    private static MVWorldObjectClient GetWorldObjectFromItemData(ShopItem item)
    {
        byte[] data = item.data;
        BytePacker koGaMaData = new BytePacker(data);
        KoGaMaPackageClient koGaMaPackageClient = new KoGaMaPackageClient(koGaMaData, readRuntimeValues: false);
        koGaMaPackageClient.InventoryInitialize();
        return koGaMaPackageClient.worldObjects[koGaMaPackageClient.worldObjectRoot];
    }

    public void PurchaseItem(ShopItem item)
    {
        repositoryController.PurchaseClientShopItem(item, UpdateContent);
    }

    public void HighlightAtCategoryWithSlot(UIPushOption options, int categoryId, int slotPosition) { }
    public void OpenTab(UIPushOption options, int categoryId) { }
    public void OpenPage(UIPushOption options, int categoryId, int slotPosition) { }
}
