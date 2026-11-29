using System;
using System.Collections.Generic;
using MV.WorldObject;

public class ClientShopRepository
{
    private readonly Dictionary<int, List<ShopItem>> repository;
    public readonly Dictionary<InventoryCategoryType, string> categories;

    public ClientShopRepository() { }

    public void AddItem(ShopItem item) { }
    public void RemoveItem(ShopItem item) { }
    public List<ShopItem> GetItemsInCategory(InventoryCategoryType category) { return default; }
    public List<ShopItem> GetItemsInCategorySlow(string category) { return default; }
    public string GetCategoryStringFromId(InventoryCategoryType category) { return default; }
    public int CategoryItemCount(InventoryCategoryType category) { return default; }
    public bool GetItemByWorldObjectTypeInCategory(InventoryCategoryType inventoryCategory, WorldObjectType wo, out ShopItem item) { item = default; return default; }
    public bool IsItemShopInventory(string itemName, InventoryCategoryType inventoryCategory) { return default; }
    public void ReorganizeBySlotPositions() { }
}
