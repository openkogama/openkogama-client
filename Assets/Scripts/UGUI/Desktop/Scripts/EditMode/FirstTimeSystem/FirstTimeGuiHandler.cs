using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.FirstTimeSystem
{
    public class FirstTimeGuiHandler
    {
        public FirstTimeGuiHandler() { }

        public void OpenTab(GameObject gameObject, int itemCategory)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IPlayerInventory x, BaseEventData y) =>
            {
                x.OpenTab(UIPushOption.Blocking, itemCategory);
            });
        }

        public void HighlightInCategoryAtSlot(GameObject gameObject, int itemCategory, int itemSlot)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IPlayerInventory x, BaseEventData y) =>
            {
                x.ActivateAtCategoryWithSlot(UIPushOption.Blocking, itemCategory, itemSlot);
            });
        }

        public void OpenPage(GameObject gameObject, int itemCategory, int slotsSlotCountPerPage)
        {
            ExecuteEvents.ExecuteHierarchy(gameObject, null, (IPlayerInventory x, BaseEventData y) =>
            {
                x.OpenPage(UIPushOption.Blocking, itemCategory, slotsSlotCountPerPage);
            });
        }

        public MVWorldObjectDocumentationType? GetDocumentationType(InventorySlot slot)
        {
            PlayerInventoryPreviewItem component = slot.Item.GetComponent<PlayerInventoryPreviewItem>();
            if (component != null)
            {
                return component.DocumentationType;
            }
            return null;
        }

        public int GetItemSlot(MVWorldObjectDocumentationType docType, GameObject gameObject, int itemCategory, InventorySlots slots, int iteration)
        {
            OpenPage(gameObject, itemCategory, slots.SlotCountPerPage * iteration);
            Dictionary<int, InventorySlot> dictionary = slots.GetSlots();
            if (dictionary == null || dictionary.Count == 0)
            {
                return 0;
            }
            foreach (InventorySlot value in dictionary.Values)
            {
                if (value.Item == null)
                {
                    continue;
                }
                MVWorldObjectDocumentationType? documentationType = GetDocumentationType(value);
                if (documentationType.HasValue && documentationType.Value == docType)
                {
                    return value.AbsoluteSlot;
                }
            }
            return GetItemSlot(docType, gameObject, itemCategory, slots, iteration + 1);
        }
    }
}
