using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryItemDragHandler : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField]
    private CanvasGroup canvasGroup;
    private static bool dragging;
    public static bool dragRejected;

    public static bool Dragging { get => default; }

    public InventoryItemDragHandler() { }

    public void OnBeginDrag(PointerEventData eventData) { }
    public void OnEndDrag(PointerEventData eventData) { }
    public void OnDrag(PointerEventData eventData) { }
    private void Update() { }
}
