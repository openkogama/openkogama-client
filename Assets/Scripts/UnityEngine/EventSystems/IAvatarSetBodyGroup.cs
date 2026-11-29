using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IAvatarSetBodyGroup : IEventSystemHandler
    {
        void SetBodyGroup(MVBody bodyGroup);
        void SelectEditorStateMachineToBodyGroup();
    }
}
