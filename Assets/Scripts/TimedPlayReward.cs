using System;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Scripting;

public class TimedPlayReward : RewardButtonBase, IUpdatecontrollerSubscriberUpdate
{
    private WaitForTicks waitForTicks;
    [SerializeField]
    private int timeInSeconds;

    public bool RewardAvailable { get; private set; }
    private int RewardXP { get; set; }
    public bool IsClaimable { get; private set; }

    public static class RewardTracker
    {
        public static bool IsCollected;
        public static Action CollectedChanged;

        public static void Reset() { }
        public static void PostResetCleanup() { }
    }

    private class RewardData
    {
        public bool rewardEnabled;
        public int timeInSeconds;
        public int xp;

        [Preserve]
        public RewardData() { }

        public override string ToString() { return default; }
    }

    public TimedPlayReward() { }

    public void Initialize() { }
    private void RequestRewardPermission() { }
    private void OnCollectedChanged() { }
    public void ClaimReward() { }
    private void OnFinishedViewingAd() { }
    private void OnFinishedRewardCollecting(UnityWebRequest www) { }
    private void OnRewardData(UnityWebRequest www) { }
    public void UpdateControllerUpdate() { }
    public void UpdateControllerFixedUpdate() { }
    private void OnDestroy() { }
}
