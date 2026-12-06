using System;
using UnityEngine.EventSystems;

public class ToggleStateHandlerFullscreen : ToggleStateHandler, IPointerDownHandler
{
    public ToggleStateHandlerFullscreen() { }

    protected override void Start() { }

    public void OnPointerDown(PointerEventData eventData)
    {
        Toggle();
    }

    public override bool CurrentToggleState()
    {
        if (FullScreenController.FullScreen != toggleState)
        {
            base.ToggleState = FullScreenController.FullScreen;
        }
        return toggleState;
    }
}
