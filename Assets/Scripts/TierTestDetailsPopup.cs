using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TierTestDetailsPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text tierText;
    [SerializeField]
    private UnityEngine.UI.Text priceText;
    [SerializeField]
    private GamePassesShop gamePassesShopPrefab;
    private GamePassTier tierToPurchase;

    public TierTestDetailsPopup() { }

    public void Initialize(GamePassTier tierToPurchase, int price) { }
    public void ShowTier() { }
    public void Test() { }
    private void OnEnable() { }
}
