using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ToggleSnapToGrid : ToggleHandler
{
    public ToggleSnapToGrid() { }

    public override void ExecuteToggleState(bool toggleState, UnityAction<bool> toggleCallback)
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IGridSnapHandler handler, BaseEventData data) =>
        {
            handler.Set(toggleState);
        });
        toggleCallback(toggleState);
    }
}
