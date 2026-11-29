using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IUIStack : IEventSystemHandler
    {
        bool StackReady { get; }
        void Push(GameObject gameObject, UIPushOption pushOption, UnityAction onPop, UIGroupFlags group = (UIGroupFlags)1);
        void Pop();
        void PopGroups(UIGroupFlags popGroups);
        void PopToGroup(UIGroupFlags group);
        bool PopToStackElement(GameObject gameObject);
        bool IsUIElementBlocked(GameObject gameObject);
        bool PeakAllowsChatOverlay();
        GameObject Peak();
        void DebugStack();
    }
}
