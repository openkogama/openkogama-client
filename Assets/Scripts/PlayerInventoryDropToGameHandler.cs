using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerInventoryDropToGameHandler : MonoBehaviour, IDropHandler
{
    public PlayerInventoryDropToGameHandler() { }

    public void OnDrop(PointerEventData eventData)
    {
        PlayerInventoryPreviewItem component = eventData.selectedObject.GetComponent<PlayerInventoryPreviewItem>();
        component.SlotPressed();
    }
}
