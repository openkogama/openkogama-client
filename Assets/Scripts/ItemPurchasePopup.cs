using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemPurchasePopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text cost;
    [SerializeField]
    private UnityEngine.UI.Text nonSubscriberCost;
    [SerializeField]
    private UnityEngine.UI.Text itemName;
    [SerializeField]
    private RawImage itemImage;
    [SerializeField]
    private UnityEngine.UI.Text description;
    [SerializeField]
    private ItemPurchaseConfirmationPopup confirmationPopup;
    private ShopItem item;

    public ItemPurchasePopup() { }

    private void Initialize(RawImage image, string nameText, string priceGold, string desc) { }
    public void Initialize(RawImage image, ShopItem shopItem) { }
    public void Initialize(RawImage image, InventoryItem invItem) { }
    public void OnPurchaseClicked() { }
    private void PurchaseItem(IPurchaseClientShopItem x) { }
    private void ConfirmationCallback(bool result) { }
}
