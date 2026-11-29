using System;
using MV.Common;

public class GoldRewardManager
{
    private bool isGoldRewardGame;
    private bool isCountingDownGoldReward;
    private bool isGoldRewardDone;
    private float startTime;

    public bool IsGoldRewardGame { get => default; }
    public bool IsCountingDownGoldReward { get => default; }
    public bool IsGoldRewardDone { get => default; }

    public GoldRewardManager() { }

    public void Initialize(bool isGoldRewardGame) { }
    public void StartGoldRewardCountdownWhenReady() { }
    public float GetGoldRewardTimeLeft() { return default; }
    public float GetGoldRewardCountdownProgressPercentage() { return default; }
    public void OnClaimGoldReward() { }
    public bool CanGetGoldReward() { return default; }
    private void OnAvatarChangeState(SpawnRoleModeType avatarMode) { }
    private void StartGoldRewardCountdown() { }
}
