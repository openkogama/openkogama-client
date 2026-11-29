using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject.GamePassSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TierLockedDetailsPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text tierText;
    [SerializeField]
    private UnityEngine.UI.Text headerText;
    [SerializeField]
    private UnityEngine.UI.Text lockedDescriptionText;
    [SerializeField]
    private UnityEngine.UI.Text lockedButtonText;
    [SerializeField]
    private ProgressBar tierProgressBar;
    [SerializeField]
    private UnityEngine.UI.Text progressText;
    [SerializeField]
    private GamePassesShop gamePassesShopPrefab;
    [SerializeField]
    private TierUnlockDetailsPopup tierUnlockDetailsPrefab;
    private GamePassTier tierToPurchase;
    private UnityAction onPurchaseSuccessful;

    public TierLockedDetailsPopup() { }

    public void Initialize(GamePassTier tierToPurchase, UnityAction OnPurchaseSuccessful) { }
    public void ShowTier() { }
    public void ShowLockedTier() { }
    private void UpdateLockedText() { }
    private string GetHeaderText() { return default; }
    private string GetLockedButtonText() { return default; }
    private string GetLockedDescription() { return default; }
    private GamePassTier GetLockedTier() { return default; }
    private void UpdateTierProgressBar() { }
    private int ReduceGamePointsWithPreviousTierRequirements(GamePassTier gamePassTierToDisplay, int gamePoints, Dictionary<GamePassTier, PlayerTierState> gameTierShopStatus) { return default; }
    private void OnEnable() { }
    private void ShowPurchasePopup() { }
}
