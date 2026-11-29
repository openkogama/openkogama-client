using System;
using MV.Common;

public static class MVClientSettings
{
    private static ClientSettingFlags flags;
    private static bool flagsSet;

    public static ClientSettingFlags ClientSettingFlags { get => default; set { } }
    public static int PostGameInterstitialIntervalInSeconds { get; set; }
    public static int ReviveFlags { get; set; }
    public static bool TouristChatAllowed { get => default; }
    public static bool EnableSentry { get => default; }
    public static bool ShowTouristPromotion { get => default; }
    public static bool SpinEnabled { get => default; }
    public static bool PostGameInterstitialEnabled { get => default; }
    public static bool SeekAdConsent { get => default; }
    public static bool JoinFlowAdsEnabled { get => default; }
    public static bool WebAdSDKsEnabled { get => default; }
    public static bool GameDistributionAdsEnabled { get => default; }
    public static bool PokiAdsEnabled { get => default; }
    public static bool CrazyAdsEnabled { get => default; }
    public static bool PlayButtonAdsRegisteredUsers { get => default; }
    public static bool FirstPreviewTierFreeEnabled { get => default; }
    public static bool ReviveEnabled { get => default; }
    public static bool PlayButtonAdsEnabled { get => default; }
    public static bool BoostersEnabled { get => default; }
    public static bool InterstitialsAdsEnabled { get => default; }
    public static bool RewardedAdsEnabled { get => default; }
    public static bool EnableStathat { get => default; }
    public static bool IsSubscriber { get => default; }

    public static bool IsFlagSet(ClientSettingFlags flag) { return default; }
    private static bool IsReviveFlagEnabledForSessionType() { return default; }
}
