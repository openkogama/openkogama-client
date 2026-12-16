using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickForwardingButton : JoystickBase
{
    private Vector2 startPosition;
    private bool isDragging;
    [SerializeField]
    private JoystickBase joystickBase;
    [SerializeField]
    private float deadZoneBase = 10f;

    private float DeadZone => ResolutionManager.PixelsToPhysicalDistance.x * deadZoneBase;

    public JoystickForwardingButton() { }

    public override void OnDrag(PointerEventData eventData) { }
    public override void OnPointerDown(PointerEventData eventData) { }

    public override void OnPointerUp(PointerEventData eventData)
    {
        joystickBase.OnPointerUp(eventData);
        isDragging = false;
    }

    private void OnDisable()
    {
        isDragging = false;
    }
}
