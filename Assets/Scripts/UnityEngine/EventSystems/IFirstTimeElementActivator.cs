using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
    public interface IFirstTimeElementActivator : IEventSystemHandler
    {
        void RegisterActivatableElement(IActivatableFirstTimeUiElement firstTimeEventHandlerListener);
        void UnRegisterActivatableElement(IActivatableFirstTimeUiElement firstTimeEventHandlerListener);
        void RequestEvaluateActivatableElements();
        void SkipFirstTimeEvent(FirstTimeEvent firstTimeEvent, FirstTimeActivatableElementBase firstTimeActivatable);
    }
}
