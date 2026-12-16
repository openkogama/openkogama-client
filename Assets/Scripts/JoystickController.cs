using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class JoystickController : JoystickBase
{
    private float alphaOn = 0.5f;
    [SerializeField]
    private JoystickBase joystick;
    [SerializeField]
    private RectTransform rectTransform;
    [SerializeField]
    private RectTransform startPosVisulization;
    [SerializeField]
    private CanvasGroup canvasGroup;

    public JoystickController() { }

    public override void OnDrag(PointerEventData eventData)
    {
        joystick.OnDrag(eventData);
    }

    public override void OnPointerDown(PointerEventData eventData) { }

    public override void OnPointerUp(PointerEventData eventData)
    {
        canvasGroup.alpha = 0f;
        joystick.OnPointerUp(eventData);
    }

    private void OnDisable() { }
}
