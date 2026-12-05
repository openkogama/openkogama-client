using System;
using System.Collections.Generic;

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
        itemCategoryID = (int)((Dictionary<object, object>)outData[key])[(byte)112];
        itemTypeID = (int)((Dictionary<object, object>)outData[key])[(byte)15];
        name = (string)((Dictionary<object, object>)outData[key])[(byte)10];
        description = (string)((Dictionary<object, object>)outData[key])[(byte)103];
        data = (byte[])((Dictionary<object, object>)outData[key])[(byte)11];
        resellable = (bool)((Dictionary<object, object>)outData[key])[(byte)100];
        priceGold = (int)((Dictionary<object, object>)outData[key])[(byte)75];
        slotPosition = (int)((Dictionary<object, object>)outData[key])[(byte)98];
    }

    public ShopItem(InventoryItem inventoryItem) { }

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
