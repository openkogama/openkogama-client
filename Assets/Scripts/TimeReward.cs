using System;
using System.Collections.Generic;
using UnityEngine.Networking;
using UnityEngine.Scripting;

public class TimeReward : IUpdatecontrollerSubscriberUpdate
{
    private RewardStateBase rewardStateBase;

    public event EventHandler<RewardStateDataEventArgs> RewardStateChanged;

    private abstract class RewardStateBase
    {
        protected RewardStateDataEventArgs rewardStateEventArgs;

        public RewardStateDataEventArgs RewardStateEventArgs { get => default; }

        protected RewardStateBase() { }

        public abstract RewardStateBase Update();
        public abstract void Destroy();
    }

    private class RequestRewardData : RewardStateBase
    {
        private RequestRewardDataStatus requestedRewardDataStatus;
        private RewardCountdown rewardCountdown;
        private bool testRewardEnabled;

        private enum RequestRewardDataStatus
        {
            Requested = 0,
            Accepted = 1,
            Denied = 2
        }

        private class RewardData
        {
            public bool rewardEnabled;
            public int timeInSeconds;
            public int gold;

            [Preserve]
            public RewardData() { }

            public override string ToString() { return default; }
        }

        public RequestRewardData() { }

        private void TestExternalCallBack(string function, Action<Dictionary<string, object>> action) { }
        public override RewardStateBase Update() { return default; }
        private void OnRewardData(UnityWebRequest www) { }
        public override void Destroy() { }
    }

    private class RewardCountdown : RewardStateBase
    {
        private WaitForTicks waitForTicks;

        public RewardCountdown(int timeInSeconds, int amountGold) { }

        public override void Destroy() { }
        public override RewardStateBase Update() { return default; }
    }

    private class RequestReward : RewardStateBase
    {
        public RequestReward() { }

        public override void Destroy() { }
        public override RewardStateBase Update() { return default; }
    }

    private class RewardDone : RewardStateBase
    {
        public RewardDone() { }

        public override void Destroy() { }
        public override RewardStateBase Update() { return default; }
    }

    public TimeReward() { }

    public void Init() { }
    public void UpdateControllerFixedUpdate() { }
    public void UpdateControllerUpdate() { }
    public void DestroyRewardRequest() { }
}
