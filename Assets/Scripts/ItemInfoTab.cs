using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemInfoTab : ManageItemPage
{
    [SerializeField]
    private UnityEngine.UI.Text itemName;
    [SerializeField]
    private UnityEngine.UI.Text description;
    [SerializeField]
    private RawImage previewImage;

    public ItemInfoTab() { }

    public override void Initialize(RawImage preview, InventoryItem item) { }
}
