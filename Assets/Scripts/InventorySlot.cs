using System;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    [SerializeField]
    private NotificationFade fade;

    public int AbsoluteSlot { get; private set; }

    public GameObject Item
    {
        get
        {
            if (transform.childCount > 1)
            {
                return transform.GetChild(transform.childCount - 1).gameObject;
            }
            if (transform.childCount > 0 && fade == null)
            {
                return transform.GetChild(0).gameObject;
            }
            return null;
        }
    }

    public InventorySlot() { }

    public void Clear()
    {
        if (Item != null)
        {
            Object.Destroy(Item);
        }
    }

    public void UpdateAbsoluteSlotValue(int slotValue)
    {
        absoluteSlotValue = slotValue;
    }

    public void HighlightSlot()
    {
        fade.Activate();
    }

    public void Set(GameObject item)
    {
        if (!(item == null))
        {
            item.transform.SetParent(transform, worldPositionStays: false);
            item.GetComponent<RectTransform>().localPosition = Vector3.zero;
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.selectedObject != null && eventData.selectedObject.GetComponent<InventoryItemMetaData>() != null)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IGameObjectDroppedInSlot x, BaseEventData y) =>
            {
                x.SlotChanged(eventData.selectedObject, AbsoluteSlot);
            });
        }
    }
}
