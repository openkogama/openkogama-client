using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnterPlayModeButton : MonoBehaviour, IPointerDownHandler
{
    public Action enteringPlayMode;

    public EnterPlayModeButton() { }

    public void OnPointerDown(PointerEventData eventData)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Cursor.lockState = CursorLockMode.Locked;
#endif
    }

    public void Execute()
    {
        if (enteringPlayMode != null)
        {
            enteringPlayMode();
        }
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IEditModeController x, BaseEventData y) =>
        {
            x.EnterPlayMode();
        });
    }
}
