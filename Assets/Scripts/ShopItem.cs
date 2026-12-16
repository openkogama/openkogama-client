using System;
using System.Collections.Generic;
using MV.Common;

public class ShopItem
{
    public readonly int itemID;
    public readonly int itemCategoryID;
    public readonly int itemTypeID;
    public string name;
    public string description;
    public readonly byte[] data;
    public readonly bool resellable;
    public readonly int priceGold;
    public int slotPosition;

    public ShopItem(int key, Dictionary<object, object> outData)
    {
        itemID = key;
        itemCategoryID = (int)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.ItemCategoryID];
        itemTypeID = (int)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.ItemTypeID];
        name = (string)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.itemName];
        description = (string)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.ItemDescription];
        data = (byte[])((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.ItemData];
        resellable = (bool)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.Resellable];
        priceGold = (int)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.PriceGold];
        slotPosition = (int)((Dictionary<object, object>)outData[key])[(byte)DBQueryKeys.PositionIndex];
    }

    public ShopItem(InventoryItem inventoryItem)
    {
        itemID = inventoryItem.itemID;
        itemCategoryID = inventoryItem.itemCategoryID;
        itemTypeID = inventoryItem.itemTypeID;
        name = inventoryItem.name;
        description = inventoryItem.description;
        data = inventoryItem.data;
        resellable = inventoryItem.resellable;
        priceGold = inventoryItem.priceGold;
        slotPosition = inventoryItem.slotPosition;
    }

    public void ApplyLocalDescriptionOverride(MVWorldObjectDocumentationType t)
    {
        if (InventoryItem.localItemDescriptionOverride.ContainsKey(t))
        {
            InventoryItem.ItemDescription itemDescription = InventoryItem.localItemDescriptionOverride[t];
            name = itemDescription.Name;
            description = itemDescription.Description;
        }
    }
}
