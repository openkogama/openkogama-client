using System;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TierPurchaseNotEnoughGoldErrorPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text tierText;

    public TierPurchaseNotEnoughGoldErrorPopup() { }

    public void Initialize(GamePassTier tierToPurchase) { }
    public void GetGold() { }
}
