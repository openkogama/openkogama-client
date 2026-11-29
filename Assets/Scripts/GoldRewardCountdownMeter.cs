using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GoldRewardCountdownMeter : MonoBehaviour
{
    [SerializeField]
    private GameObject goldRewardCountdownUI;
    [SerializeField]
    private ProgressBar countdownProgressBar;
    [SerializeField]
    private UnityEngine.UI.Text countdownText;
    [SerializeField]
    private GameObject goldRewardClaimableUI;
    [SerializeField]
    private GamePassesTextBubble tipBubble;
    [SerializeField]
    private GameObject claimGoldRewardPopupPrefab;
    private bool isDone;

    public GoldRewardCountdownMeter() { }

    private void Start() { }
    private void OnEnable() { }
    private void Update() { }
    private void UpdateCountdownVisibility() { }
    private static bool IsGoldRewardCountdownActive() { return default; }
    private void UpdateCountDownProgress() { }
    private static string GetClaimText() { return default; }
    public void TryShowClaimGoldRewardPopup() { }
}
