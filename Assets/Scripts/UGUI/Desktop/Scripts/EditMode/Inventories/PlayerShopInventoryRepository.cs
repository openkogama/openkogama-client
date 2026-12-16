using System;
using System.Collections.Generic;
using ExitGames.Client.Photon;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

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

        public int ShopCategoryItemCount(InventoryCategoryType category)
        {
            return clientShopRepository.CategoryItemCount(category);
        }

        public List<ShopItem> GetShopItemsInCategorySlow(string category)
        {
            return clientShopRepository.GetItemsInCategorySlow(category);
        }

        public void Setup(ExitGames.Client.Photon.EventData photonEvent)
        {
            if (playerInventoryRepository == null)
            {
                playerInventoryRepository = new PlayerInventoryRepository();
            }
            if (clientShopRepository == null)
            {
                clientShopRepository = new ClientShopRepository();
            }
        }

        public void RemoveItemFromInventory(int itemID)
        {
            playerInventoryRepository.RemoveItem(itemID);
            OnInventoryChanged?.Invoke();
        }

        public void AddShopItems(Dictionary<object, object> outData, bool isDone)
        {
            foreach (int key in outData.Keys)
            {
                clientShopRepository.AddItem(new ShopItem(key, (Dictionary<object, object>)outData[key]));
            }
            if (isDone)
            {
                clientShopRepository.ReorganizeBySlotPositions();
            }
        }

        public void FailedToAddItem()
        {
            OnFailedToAddItem?.Invoke();
        }

        public void AddItemToInventory(InventoryItem item)
        {
            playerInventoryRepository.AddItem(item);
            OnInventoryChanged?.Invoke();
            OnInventoryItemAdded?.Invoke(item.itemCategoryID, item.slotPosition, true);
        }

        public void UpdatePlayerShopInventoryID(int itemID, int shopInventoryID)
        {
            playerInventoryRepository.UpdateShopInventoryID(itemID, shopInventoryID);
        }

        public int HighestSlotIndex(InventoryCategoryType categoryID)
        {
            return playerInventoryRepository.HighestSlotIndex(categoryID);
        }

        public InventoryItem AddPurchasedItem(ShopItem shopItem)
        {
            InventoryItem inventoryItem = playerInventoryRepository.AddPurchasedItem(shopItem);
            OnInventoryChanged?.Invoke();
            OnInventoryItemAdded?.Invoke(shopItem.itemCategoryID, inventoryItem.slotPosition, false);
            clientShopRepository.RemoveItem(shopItem);
            clientShopRepository.ReorganizeBySlotPositions();
            return inventoryItem;
        }

        public bool HasShopWorldObjectType(WorldObjectType worldObjectType)
        {
            foreach (InventoryCategoryType key in playerInventoryRepository.categories.Keys)
            {
                if (playerInventoryRepository.GetItemByWorldObjectTypeInCategory(key, worldObjectType, out InventoryItem _))
                {
                    return true;
                }
            }
            return false;
        }

        public void RemoveInventoryItem(InventoryItem previewedItem)
        {
            playerInventoryRepository.RemoveItem(previewedItem);
            OnInventoryChanged?.Invoke();
        }

        public int CountInventoryItemsWithOriginalID(InventoryItem item)
        {
            return playerInventoryRepository.CountItemsWithOriginalID(item);
        }

        public List<InventoryItem> GetInventoryItemsInCategorySlow(string s)
        {
            return playerInventoryRepository.GetItemsInCategorySlow(s);
        }

        public void SwapInventoryItemSlotPositions(InventoryItem source, InventoryItem destination)
        {
            int slotPosition = source.slotPosition;
            source.slotPosition = destination.slotPosition;
            destination.slotPosition = slotPosition;
        }

        public string GetShopCategoryStringFromId(InventoryCategoryType inventoryCategoryType)
        {
            return clientShopRepository.GetCategoryStringFromId(inventoryCategoryType);
        }

        public bool GetInventoryItemByWorldObjectTypeInCategory(InventoryCategoryType pickups, WorldObjectType worldObjectType, out InventoryItem item)
        {
            return playerInventoryRepository.GetItemByWorldObjectTypeInCategory(pickups, worldObjectType, out item);
        }

        public bool GetShopItemByWorldObjectTypeInCategory(InventoryCategoryType pickups, WorldObjectType woType, out ShopItem item)
        {
            return clientShopRepository.GetItemByWorldObjectTypeInCategory(pickups, woType, out item);
        }

        public void UpdateItemData(int itemID, int itemCategoryID, byte[] data)
        {
            playerInventoryRepository.UpdateItemData(itemID, itemCategoryID, data);
        }

        public void RefreshInventory(Dictionary<object, object> inventoryData, long inventoryVersion)
        {
            if (inventoryVersion == lastKnownInventoryVersion)
            {
                Debug.Log("Inventory did not change");
                return;
            }
            playerInventoryRepository.ClearAllCategories();
            foreach (int key in inventoryData.Keys)
            {
                Dictionary<object, object> dictionary = (Dictionary<object, object>)inventoryData[key];
                InventoryItem inventoryItem = new InventoryItem(key, dictionary);
                if (!inventoryItem.isDeleted)
                {
                    inventoryItem.slotPosition = (int)dictionary[(byte)DBQueryKeys.SlotIndex];
                    playerInventoryRepository.AddItem(inventoryItem);
                }
                if (MVGameControllerBase.Game.ItemBusinessLogic.GetItem(key) == null)
                {
                    MVGameControllerBase.Game.ItemBusinessLogic.AddItemWithNoData(key, inventoryItem.resellable, inventoryItem.itemCategoryID, inventoryItem.itemTypeID, inventoryItem.name);
                }
            }
            lastKnownInventoryVersion = inventoryVersion;
            Debug.Log($"OnInventoryChanged: {OnInventoryChanged}");
            OnInventoryChanged?.Invoke();
        }
    }
}
