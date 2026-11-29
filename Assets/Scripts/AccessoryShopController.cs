using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AccessoryShopController : MonoBehaviour, IInventoryChanged, IAttachToBody, IAccessoryInventoryControl
{
    private InventoryController inventoryController;
    private Transform previewItemsRoot;
    private Dictionary<int, TabState> tabs;
    private int selectedTab;
    private AccessoryAttacher accessoryAttacher;
    private int currentlyAttachingID;
    private bool attachingReady;
    private AccessoryCategoryClient startingCategory;
    private bool displayShopItems;
    [SerializeField]
    private AccessoryInventoryViewItem accessoryInventoryItemPrefab;
    [SerializeField]
    private int numberOfSlotsPrPage;
    [SerializeField]
    private InventoryController inventoryControllerPrefab;
    private AccessoryViewController accessoryViewController;
    private UIPushOption currentlyPushOption;
    private UIPushOption pushOption;
    private AccessoryDataClient accessoryDataToShow;
    private bool firstTimeSetup;

    public AccessoryShopController() { }

    private void Setup() { }
    public void Activate(UIPushOption pushOption) { }
    public void OpenInventoryAtItem(UIPushOption pushOption, AccessoryDataClient accessoryData) { }
    public void Activate(UIPushOption pushOption, AccessoryCategoryClient category) { }
    private void ReadyCallbackAccessoryView() { }
    private IEnumerator OpenAccessoryViewDelayed() { return default; }
    public void DisplayPurchasableItems(bool displayShopItems) { }
    public void RefreshItems() { }
    private void ReadyCallback() { }
    private void ClearShop() { }
    private void DisplayAllItems() { }
    private void AddDynamicTab(AccessoryCategoryClient category) { }
    private void CreateAndAddTab(AccessoryCategoryClient category, int highestSlotIndex) { }
    private void DisplayOwnedItems() { }
    private int GetOwnedAmount(List<AccessoryDataClient> accessoryList) { return default; }
    private void SetAccessoriesToSelectable(bool selectable) { }
    public void InventoryChanged() { }
    public void ResetAfterBundlePurchase() { }
    private void PageTurned(int dir) { }
    private void TabSelected(int tabId) { }
    private void OnPop() { }
    private void UpdateContent() { }
    private void UpdateContentWithBody(MVBody avatarBody) { }
    private List<AccessoryDataClient> GetAccessoryDataFromCategoryType(AccessoryCategoryClient category) { return default; }
    public void AttachToBody(int productId, float offset, float scale) { }
    private void Attach(MVBody body, float offset, float scale) { }
    private void AttacherFinished() { }
}
