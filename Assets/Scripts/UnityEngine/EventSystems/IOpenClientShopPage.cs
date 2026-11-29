using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IOpenClientShopPage : IEventSystemHandler
    {
        void OpenPage(UIPushOption options, int categoryId, int slotPosition);
    }
}
