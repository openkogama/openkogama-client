using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using MV.WorldObject;

namespace UGUI.Desktop.Scripts.EditMode.Inventories
{
    public class PlayerShopInventoryRepository
    {
        private long lastKnownInventoryVersion = -1;
        public Action OnFailedToAddItem;
        public Action OnInventoryChanged;
        public Action OnFailedToLoadItem;
        public Action<int, int, bool> OnInventoryItemAdded;
        public float ItemLoadingTick = -3.4028235e+38f;

        private ClientShopRepository clientShopRepository { get; set; } = new ClientShopRepository();
        private PlayerInventoryRepository playerInventoryRepository { get; set; } = new PlayerInventoryRepository();
        public Dictionary<InventoryCategoryType, string> InventoryCategories => playerInventoryRepository.categories;
        public Dictionary<InventoryCategoryType, string> ShopCategories => clientShopRepository.categories;

        public PlayerShopInventoryRepository() { }

        public int ShopCategoryItemCount(InventoryCategoryType category) { return default; }
        public List<ShopItem> GetShopItemsInCategorySlow(string category) { return default; }
        public void Setup(ExitGames.Client.Photon.EventData photonEvent) { }
        public void RemoveItemFromInventory(int itemID) { }
        public void AddShopItems(Dictionary<object, object> outData, bool isDone) { }
        public void FailedToAddItem() { }
        public void AddItemToInventory(InventoryItem item) { }
        public void UpdatePlayerShopInventoryID(int itemID, int shopInventoryID) { }
        public int HighestSlotIndex(InventoryCategoryType categoryID) { return default; }
        public InventoryItem AddPurchasedItem(ShopItem shopItem) { return default; }
        public bool HasShopWorldObjectType(WorldObjectType worldObjectType) { return default; }
        public void RemoveInventoryItem(InventoryItem previewedItem) { }
        public int CountInventoryItemsWithOriginalID(InventoryItem item) { return default; }
        public List<InventoryItem> GetInventoryItemsInCategorySlow(string s) { return default; }

        public void SwapInventoryItemSlotPositions(InventoryItem source, InventoryItem destination)
        {
            int slotPosition = source.slotPosition;
            source.slotPosition = destination.slotPosition;
            destination.slotPosition = slotPosition;
        }

        public string GetShopCategoryStringFromId(InventoryCategoryType inventoryCategoryType) { return default; }
        public bool GetInventoryItemByWorldObjectTypeInCategory(InventoryCategoryType pickups, WorldObjectType worldObjectType, out InventoryItem item) { item = default; return default; }
        public bool GetShopItemByWorldObjectTypeInCategory(InventoryCategoryType pickups, WorldObjectType woType, out ShopItem item) { item = default; return default; }

        public void UpdateItemData(int itemID, int itemCategoryID, byte[] data)
        {
            playerInventoryRepository.UpdateItemData(itemID, itemCategoryID, data);
        }

        public void RefreshInventory(Dictionary<object, object> inventoryData, long inventoryVersion) { }
    }
}
