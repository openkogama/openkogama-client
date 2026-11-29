using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.AdIntegration;
using UnityEngine;
using UnityEngine.EventSystems;

public class BoostMenuController : MonoBehaviour, IBoostAdController
{
    [SerializeField]
    private BoostMenuItem boostPrefab;
    [SerializeField]
    private RectTransform boostItemsScrollRect;
    [SerializeField]
    private RectTransform boostItemsContent;
    private BoostType adRewardType;
    private Action<bool> boostUnlockedCallback;

    public BoostMenuController() { }

    public void Initialize() { }
    public void TryShowAd(BoostType type, Action<bool> OnUnlockedCallback) { }
    private void RewardedAdCallback(RewardedAdResult obj) { }
    private void OnAdFinished(bool adWasSuccessful) { }
    private IEnumerator FixContentPivot() { return default; }
    private List<Boost> GetSortedBoosts(Dictionary<BoostType, Boost> boosts, BoostController boostController) { return default; }
}
