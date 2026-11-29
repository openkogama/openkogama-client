using System;
using Assets.Scripts.AdIntegration;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClaimGoldRewardPopup : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Text goldRewardText;
    [SerializeField]
    private GameObject goldRewardUnlockedPopupPrefab;

    public ClaimGoldRewardPopup() { }

    private void Start() { }
    private void OnDestroy() { }
    private void Update() { }
    public void OnClickClaimGoldAd() { }
    public void OnClickClaimGoldSubscriber() { }
    private void RewardedAdCallback(RewardedAdResult obj) { }
    private void OnAdFinished(bool adWasSuccessful) { }
    private void CreateErrorMessage() { }
    private void ClaimGold() { }
}
