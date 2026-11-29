using System;
using UnityEngine.EventSystems;

public class ToggleStateHandlerFullscreen : ToggleStateHandler, IPointerDownHandler
{
    public ToggleStateHandlerFullscreen() { }

    protected override void Start() { }
    public void OnPointerDown(PointerEventData eventData) { }
    public override bool CurrentToggleState() { return default; }
}
