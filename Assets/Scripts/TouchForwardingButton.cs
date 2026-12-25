using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityStandardAssets.CrossPlatformInput;

public class TouchForwardingButton : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
{
    [SerializeField]
    private TouchPadAbsolute touchPadAbsolute;
    [SerializeField]
    private bool horizontalEnabled = true;
    [SerializeField]
    private bool verticalEnabled = true;
    private bool initialized;

    public TouchForwardingButton() { }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (initialized)
        {
            touchPadAbsolute.OnPointerUp(eventData);
        }
    }

    private void Start()
    {
        initialized = touchPadAbsolute != null;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        TouchPadAbsolute.State state = TouchPadAbsolute.State.None;
        if (horizontalEnabled)
        {
            state |= TouchPadAbsolute.State.Horizontal;
        }
        if (verticalEnabled)
        {
            state |= TouchPadAbsolute.State.Vertical;
        }
        if (initialized)
        {
            touchPadAbsolute.AxisState = state;
            touchPadAbsolute.OnPointerDown(eventData);
        }
    }
}
