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

    public override void Initialize(RawImage image, InventoryItem item) { }
    public void OnRemoveFromInventory() { }
    public void OnConfirmation(bool affirmative, ConfirmationPopup popup) { }
}
