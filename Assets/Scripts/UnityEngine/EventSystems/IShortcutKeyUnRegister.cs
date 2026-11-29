using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IShortcutKeyUnRegister : IEventSystemHandler
    {
        void UnRegisterShortcutKey(KogamaControls kogamaControl, KeyState keyState);
    }
}
