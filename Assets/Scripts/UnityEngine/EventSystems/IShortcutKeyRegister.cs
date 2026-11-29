using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IShortcutKeyRegister : IEventSystemHandler
    {
        void RegisterShortcutKey(KogamaControls kogamaControl, KeyState keyState, UnityAction callback);
    }
}
