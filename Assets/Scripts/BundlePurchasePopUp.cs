using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BundlePurchasePopUp : MonoBehaviour
{
    private AccessoryBundleClient bundleDataClient;
    [SerializeField]
    private UnityEngine.UI.Text priceText;
    [SerializeField]
    private UnityEngine.UI.Text originalPriceText;
    [SerializeField]
    private GameObject discountTag;
    [SerializeField]
    private UnityEngine.UI.Text discountTagText;
    [SerializeField]
    private AccessoryTimeLimitDisplayer timeLimitDisplayer;
    [SerializeField]
    private GameObject freeLabel;
    private int originalPrice;
    private UnityAction<bool> resultCallback;

    public BundlePurchasePopUp() { }

    public void Initialize(AccessoryBundleClient bundleDataClient, int price, int originalPrice, UnityAction<bool> resultCallback) { }
    public void Purchase() { }
    public void Exit() { }
    private void OnGoldPurchaseDialogResult(bool result) { }
    public void Pop() { }
    private void HandlePrices(AccessoryBundleClient bundleDataClient) { }
    private void HandleNotOwnedUI() { }
}
