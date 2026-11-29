using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScrollBarAutoHide : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [SerializeField]
    private NotificationFade scrollBarFader;
    [SerializeField]
    private CanvasGroup scrollbarCanvasGroup;

    public ScrollBarAutoHide() { }

    public void OnBeginDrag(PointerEventData eventData) { }
    public void OnEndDrag(PointerEventData eventData) { }
}
