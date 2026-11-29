using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IAddItemFromInventory : IEventSystemHandler
    {
        void OnAddItemFromInventory(InventoryItem item);
    }
}
