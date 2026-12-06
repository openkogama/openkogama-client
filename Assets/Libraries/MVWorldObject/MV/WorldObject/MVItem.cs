using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.WorldObject
{
    public class MVItem
    {
        public int itemID;
        public int itemCategoryID;
        public int itemTypeID;
        public int originalItemID;
        public int marketPlaceItemID;
        public string name;
        public string description;
        public byte[] data;
        public bool hasData;
        public bool resellable;
        public int authorProfileID;
        public int shopInventoryID;
        public int priceGold;
        public bool isDeleted;
        public string imagePath;

        public MVItem()
        {
        }

        public override string ToString()
        {
            return $"Name: {name} ItemID: {itemID} ItemTypeID: {itemTypeID}\nPriceGold: {priceGold} Resellable: {resellable} \n";
        }
    }
}
