using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class EditModeRepositoryController : MonoBehaviour
{
    private ShopItem currentlyBuyingItem;

    public EditModeRepositoryController() { }

    public void PurchaseClientShopItem(ShopItem item, UnityAction UpdateContent) { }
    private void OnConfirmed(bool confirmed, ConfirmationPopup confirmationPopup) { }
    private void PurchaseClientShopItem() { }
    public void ProductPurchaseResponseHandler(int returnCode, Dictionary<object, object> data) { }
}
