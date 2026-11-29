using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IAccessoryClicked : IEventSystemHandler
    {
        void OpenAccessoryManagementScreen(AccessoryDataClient accessoryData);
        void OpenCategoryScreen(bool canSortByInventory);
        void UpdateHighlightedTab(AccessoryCategoryClient category);
        void DisplayCategoryFeatures(AccessoryCategoryClient category);
    }
}
