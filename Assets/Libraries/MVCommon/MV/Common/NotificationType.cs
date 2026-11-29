using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    public enum NotificationType
    {
        None = 0,
        Kill = 1,
        FriendRequest = 2,
        PlayerJoined = 3,
        PlayerLeft = 4,
        XP = 5,
        ModalNotification = 6,
        FriendRequestAccepted = 7,
        LevelUp = 8,
        WonRareSpinReward = 9,
        Requirement = 10,
        SpinReady = 11,
        GoldRewardReady = 12,
        AdReady = 13,
        TeamNotification = 14,
        PlayerTip = 15,
        JetPackOverheating = 16,
        OpenInventory = 17,
        FirstTimeXPRewarded = 18,
        RegisterToChat = 19,
        WinningWarning = 20,
        KillPrimary = 21,
        TimeAttackFlagDebriefing = 22,
        HurryUp = 23,
        FlagHighScore = 24,
        CurrentProgress = 25,
        TimeAttackFlagCountDown = 26,
        WaitCountDown = 27,
        NextLevelReward = 28,
        SubscriberJoined = 29,
        XPBoost = 30,
        TierUnlocked = 31
    }
}
