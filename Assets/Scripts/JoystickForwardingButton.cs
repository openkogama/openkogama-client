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

    public override void OnDrag(PointerEventData eventData)
    {
        if (Mathf.Approximately(DeadZone, 0f) || isDragging)
        {
            joystickBase.OnDrag(eventData);
        }
        else if ((eventData.position - startPosition).magnitude >= DeadZone)
        {
            isDragging = true;
            joystickBase.OnPointerDown(eventData);
        }
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (Mathf.Approximately(DeadZone, 0f))
        {
            joystickBase.OnPointerDown(eventData);
        }
        else
        {
            startPosition = eventData.position;
        }
    }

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
