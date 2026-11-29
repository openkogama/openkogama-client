using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IAccessoryInventoryControl : IEventSystemHandler
    {
        void DisplayPurchasableItems(bool displayShopItems);
        void OpenInventoryAtItem(UIPushOption pushOption, AccessoryDataClient displayShopItems);
        void ResetAfterBundlePurchase();
        void RefreshItems();
    }
}
