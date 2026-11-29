using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItemPreviewSell : ManageItemPage
{
    [SerializeField]
    private InputField itemName;
    [SerializeField]
    private InputField description;
    [SerializeField]
    private RawImage previewImage;
    [SerializeField]
    private UnityEngine.UI.Button removeFromMarketButton;
    [SerializeField]
    private UnityEngine.UI.Text sellButtonText;
    [SerializeField]
    private UnityEngine.UI.Button sellButton;
    [SerializeField]
    private ProgressBarAndroid compareSlider;
    [SerializeField]
    private RectTransform thresholdCaret;
    [SerializeField]
    private RectTransform sliderTransform;
    [SerializeField]
    private UnityEngine.UI.Text compareText;
    private InventoryItem previewItem;
    private bool addingToMarket;

    public InventoryItemPreviewSell() { }

    public override void Initialize(RawImage preview, InventoryItem item) { }
    public void AddToMarket() { }
    public void RemoveFromMarket() { }
    private void OnRemoveFromMarketplace(bool success) { }
    private void OnAddToMarketplaceReturn(bool success) { }
    private void OnLoadMarketPlaceItem(object sender, ReceivedItemFromQueryEventArgs e) { }
}
