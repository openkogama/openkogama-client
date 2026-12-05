using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemInventoryDeleteTab : ManageItemPage
{
    [SerializeField]
    private UnityEngine.UI.Text itemName;
    [SerializeField]
    private RawImage preview;
    [SerializeField]
    private UnityEngine.UI.Button deleteButton;
    private InventoryItem previewedItem;

    public ItemInventoryDeleteTab() { }

    public override void Initialize(RawImage image, InventoryItem item)
    {
        previewedItem = item;
        preview.texture = image.texture;
        itemName.text = item.name;
    }

    public void OnRemoveFromInventory()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IModalPopupCreator x, BaseEventData y) =>
        {
            x.Create(TM._("This will remove the current item from your inventory and shop. Are you sure you wish to do this?"), OnConfirmation, TM._("Remove"));
        });
    }

    public void OnConfirmation(bool affirmative, ConfirmationPopup popup) { }
}
