using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityStandardAssets.CrossPlatformInput;

public class JumpTouchForwardingButton : MonoBehaviour, IPointerUpHandler, IPointerDownHandler, IDragHandler
{
    private const float deadZoneBase = 10f;
    private bool touchPadEnabled;
    private Vector2 startPos;
    private float prevScale;
    private bool initialized;
    [SerializeField]
    private TouchPadAbsolute touchPadAbsolute;
    [SerializeField]
    private bool horizontalEnabled = true;
    [SerializeField]
    private bool verticalEnabled = true;

    private float DeadZone => ResolutionManager.PixelsToPhysicalDistance.x * 10f;

    public JumpTouchForwardingButton() { }

    private void Start()
    {
        initialized = touchPadAbsolute != null;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (initialized)
        {
            touchPadAbsolute.OnPointerUp(eventData);
            touchPadEnabled = false;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        startPos = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!touchPadEnabled && initialized && (eventData.position - startPos).magnitude > DeadZone)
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
            touchPadAbsolute.AxisState = state;
            touchPadAbsolute.OnPointerDown(eventData);
            touchPadEnabled = true;
        }
    }
}
