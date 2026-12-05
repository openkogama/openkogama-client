using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryItem
{
    public readonly int itemID;
    public readonly int itemCategoryID;
    public readonly int itemTypeID;
    public string name;
    public string description;
    public byte[] data;
    public bool hasData;
    public readonly bool resellable;
    public readonly int priceGold;
    public bool purchased;
    public readonly int authorProfileID;
    public readonly int originalItemID;
    public readonly bool isDeleted;
    public readonly bool isDefaultInvItem;
    public int shopInventoryID;
    public int slotPosition;
    public string imagePath;
    public static readonly Dictionary<MVWorldObjectDocumentationType, ItemDescription> localItemDescriptionOverride;

    public class ItemDescription
    {
        private string name;
        private string explanation;
        private string inspirational;
        private Vector3 cameraPreviewerOffset = new Vector3(0f, 0f, 0f);

        public Vector3 CameraPreviewerOffset => cameraPreviewerOffset;
        public string Name => name;
        public string Description => explanation + "\n\n" + inspirational;

        public ItemDescription(string name, string explanation, string inspirational)
        {
            this.name = name;
            this.explanation = explanation;
            this.inspirational = inspirational;
        }

        public ItemDescription(string name, string explanation, string inspirational, Vector3 cameraPreviewerOffset)
        {
            this.name = name;
            this.explanation = explanation;
            this.inspirational = inspirational;
            this.cameraPreviewerOffset = cameraPreviewerOffset;
        }
    }

    public InventoryItem()
    {
    }

    public InventoryItem(Dictionary<byte, object> data)
    {
        itemID = (int)data[40];
        itemCategoryID = (int)data[150];
        itemTypeID = (int)data[41];
        name = (string)data[42];
        this.data = (byte[])data[43];
        slotPosition = (int)data[45];
        resellable = (bool)data[138];
        authorProfileID = (int)data[137];
        originalItemID = (int)data[139];
        priceGold = (int)data[69];
        isDefaultInvItem = false;
    }

    public InventoryItem(int itemID, Dictionary<object, object> itemData)
    {
        this.itemID = itemID;
        itemCategoryID = (int)itemData[(byte)112];
        itemTypeID = (int)itemData[(byte)15];
        name = (string)itemData[(byte)10];
        description = (string)itemData[(byte)103];
        resellable = (bool)itemData[(byte)100];
        priceGold = (int)itemData[(byte)75];
        shopInventoryID = (int)itemData[(byte)104];
        authorProfileID = (int)itemData[(byte)102];
        originalItemID = (int)itemData[(byte)106];
        isDeleted = (bool)itemData[(byte)105];
        if (!isDeleted)
        {
            data = (byte[])itemData[(byte)11];
        }
        isDefaultInvItem = (bool)itemData[(byte)137];
    }

    public InventoryItem(ShopItem itemToCopy)
    {
        itemCategoryID = itemToCopy.itemCategoryID;
        itemTypeID = itemToCopy.itemTypeID;
        name = itemToCopy.name;
        description = itemToCopy.description;
        resellable = itemToCopy.resellable;
        priceGold = itemToCopy.priceGold;
        data = itemToCopy.data;
        itemID = itemToCopy.itemID;
        isDeleted = false;
        isDefaultInvItem = false;
    }

    static InventoryItem() { }

    public void ApplyLocalDescriptionOverride(MVWorldObjectDocumentationType t)
    {
        if (localItemDescriptionOverride.ContainsKey(t))
        {
            ItemDescription itemDescription = localItemDescriptionOverride[t];
            name = itemDescription.Name;
            description = itemDescription.Description;
        }
    }
}
