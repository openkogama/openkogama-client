using System;
using System.Collections.Generic;
using Assets.Scripts.AdIntegration;
using MV.Common;
using MV.WorldObject.GamePassSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TierUnlockDetailsPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text tierText;
    [SerializeField]
    private UnityEngine.UI.Text priceText;
    [SerializeField]
    private ProgressBar tierProgressBar;
    [SerializeField]
    private UnityEngine.UI.Text progressText;
    [SerializeField]
    private GameObject progressBarDivider;
    [SerializeField]
    private GameObject freeTryButton;
    [SerializeField]
    private GamePassesShop gamePassesShopPrefab;
    [SerializeField]
    private TierPurchaseNotEnoughGoldErrorPopup tierPurchaseGoldErrorPopupPrefab;
    [SerializeField]
    private TierUnlockedPopupController TierUnlockedPopupControllerPrefab;
    [SerializeField]
    private Image buttonIcon;
    private GamePassTier tierToPurchase;
    private int price;
    private UnityAction OnPurchaseSuccessful;
    private bool isWaitingForFreeTryTier;
    private bool isSubscribed;

    public TierUnlockDetailsPopup() { }

    public void Initialize(GamePassTier tierToPurchase, int price, UnityAction OnPurchaseSuccessful) { }
    public void ShowTier() { }
    public void Purchase() { }
    public void OnClickFreeTryAd() { }
    public void OnClickFreeTrySubscriber() { }
    private void OnEnable() { }
    private void OnDestroy() { }
    private void ProductPurchaseResponseHandler(int returnCode, Dictionary<object, object> purchaseResponseData) { }
    private void ShowTierUnlock(bool wasPurchased, bool wasTempUnlocked) { }
    private void HandleSuccessfulPurchase() { }
    private void UpdateTierProgressBar() { }
    private int ReduceGamePointsWithPreviousTierRequirements(GamePassTier gamePassTierToDisplay, int gamePoints, Dictionary<GamePassTier, PlayerTierState> gameTierShopStatus) { return default; }
    private void ShowAd() { }
    private void RewardedAdCallback(RewardedAdResult result) { }
    private void PreviewTier() { }
    private void OnPlayerPlanetDataUpdated() { }
}
