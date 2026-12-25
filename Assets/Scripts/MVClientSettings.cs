using System;
using MV.Common;
using MV.WorldObject.Subscription;

public static class MVClientSettings
{
    private static ClientSettingFlags flags;
    private static bool flagsSet;

    public static ClientSettingFlags ClientSettingFlags
    {
        get
        {
            return flags;
        }
        set
        {
            flags = value;
            flagsSet = true;
        }
    }

    public static int PostGameInterstitialIntervalInSeconds { get; set; }
    public static int ReviveFlags { get; set; }
    public static bool TouristChatAllowed => (ClientSettingFlags & ClientSettingFlags.TouristChatAllowed) == ClientSettingFlags.TouristChatAllowed;
    public static bool EnableSentry => (ClientSettingFlags & ClientSettingFlags.EnableClientSentry) == ClientSettingFlags.EnableClientSentry;
    public static bool ShowTouristPromotion => (ClientSettingFlags & ClientSettingFlags.ShowTouristPromotion) == ClientSettingFlags.ShowTouristPromotion;
    public static bool SpinEnabled => (ClientSettingFlags & ClientSettingFlags.SpinEnabled) == ClientSettingFlags.SpinEnabled;
    public static bool PostGameInterstitialEnabled => IsFlagSet(ClientSettingFlags.PostGameInterstitialEnabled);
    public static bool SeekAdConsent => IsFlagSet(ClientSettingFlags.SeekAdConsent);
    public static bool JoinFlowAdsEnabled => IsFlagSet(ClientSettingFlags.JoinFlowAdsEnabled) && InterstitialsAdsEnabled;
    public static bool WebAdSDKsEnabled => IsFlagSet(ClientSettingFlags.WebAdSDKSEnabled);
    public static bool GameDistributionAdsEnabled => IsFlagSet(ClientSettingFlags.GameDistributionAdSDKEnabled);
    public static bool PokiAdsEnabled => IsFlagSet(ClientSettingFlags.PokiAdsEnabled);
    public static bool CrazyAdsEnabled => (flags & ClientSettingFlags.CrazyGamesAdsEnabled) != 0;
    public static bool PlayButtonAdsRegisteredUsers => IsFlagSet(ClientSettingFlags.PlayButtonAdsRegisteredUsers);
    public static bool FirstPreviewTierFreeEnabled => IsFlagSet(ClientSettingFlags.FirstPreviewTierFreeEnabled);
    public static bool ReviveEnabled => IsReviveFlagEnabledForSessionType() && GameSetupOptions.IsReviveEnabled && (RewardedAdsEnabled || IsSubscriber);
    public static bool PlayButtonAdsEnabled
    {
        get
        {
            if (!MVGameControllerBase.IsTouristSession && (flags & ClientSettingFlags.PlayButtonAdsRegisteredUsers) == 0)
            {
                return false;
            }
            if ((flags & ClientSettingFlags.PlayButtonAdsEnabledStandalone) != 0)
            {
                return InterstitialsAdsEnabled;
            }
            return false;
        }
    }
    public static bool BoostersEnabled => (flags & ClientSettingFlags.BoostersEnabledStandalone) != 0;
    public static bool InterstitialsAdsEnabled
    {
        get
        {
            if ((flags & ClientSettingFlags.InterstitalAdsEnabledStandalone) != 0 && !IsSubscriber)
            {
                if (PlayerPrefsManager.IsFirstTimeSession)
                {
                    return (flags & ClientSettingFlags.AdEnabledForFirstTimeUsers) != 0;
                }
                return true;
            }
            return false;
        }
    }
    public static bool RewardedAdsEnabled => (flags & ClientSettingFlags.RewardedAdsEnabledStandalone) != 0 && !IsSubscriber;

    public static bool EnableStathat
    {
        get
        {
            bool flag = (ClientSettingFlags & ClientSettingFlags.StathatEnabled) == ClientSettingFlags.StathatEnabled;
            return !flagsSet || flag;
        }
    }

    public static bool IsSubscriber => ScriptHooks.Flag("free_elite") || MVGameControllerBase.Game.LocalPlayer.SubscriptionRules.SubscriptionType != SubscriptionType.None;

    public static bool IsFlagSet(ClientSettingFlags flag)
    {
        return (ClientSettingFlags & flag) == flag;
    }

    private static bool IsReviveFlagEnabledForSessionType()
    {
        if (MVGameControllerBase.IsTouristSession)
        {
            return ((ReviveFlags >> 5) & 1) != 0;
        }
        return ((ReviveFlags >> 4) & 1) != 0;
    }
}
