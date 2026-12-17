using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ContinueButtonHandler : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Action OnClick;
    private bool isMoveOverButton;

    public ContinueButtonHandler() { }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && IsOver(eventData))
        {
            Debug.Log("cursor lock pointer down");
            if (OnClick != null)
            {
                Debug.Log("Locking cursor");
                OnClick();
            }
        }
    }

    private bool IsOver(PointerEventData eventData)
    {
        GameObject target = eventData.pointerCurrentRaycast.gameObject;
        return isMoveOverButton || (target != null && target.transform.IsChildOf(transform));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isMoveOverButton = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isMoveOverButton = false;
    }
}
