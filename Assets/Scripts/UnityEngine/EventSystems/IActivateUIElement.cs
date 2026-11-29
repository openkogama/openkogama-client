using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IActivateUIElement : IEventSystemHandler
    {
        void Activate(ActivateUIElement element);
    }
}
