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

    public void OnPointerUp(PointerEventData eventData) { }

    private void Start()
    {
        initialized = touchPadAbsolute != null;
    }

    public void OnPointerDown(PointerEventData eventData) { }
}
