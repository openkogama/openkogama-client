using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace MV.Common
{
    [Flags]
    public enum ClientSettingFlags
    {
        None = 0,
        TouristChatAllowed = 1,
        EnableClientSentry = 2,
        ShowTouristPromotion = 4,
        ShowTouristAd = 8,
        SpinEnabled = 16,
        StathatEnabled = 32,
        InterstitalAdsEnabledWebGL = 64,
        RewardedAdsEnabledWebGL = 128,
        GamePassSilentReleaseEnabled = 256,
        PostGameInterstitialEnabled = 512,
        BoostersEnabledWebGL = 1024,
        BoostersEnabledAndroid = 2048,
        SeekAdConsent = 4096,
        JoinFlowAdsEnabled = 8192,
        InterstitalAdsEnabledAndroid = 16384,
        RewardedAdsEnabledAndroid = 32768,
        WebAdSDKSEnabled = 65536,
        PlayButtonAdsRegisteredUsers = 131072,
        GameDistributionAdSDKEnabled = 262144,
        PokiAdsEnabled = 524288,
        PlayButtonAdsEnabled = 1048576,
        PlayButtonAdsEnabledMobile = 2097152,
        FirstPreviewTierFreeEnabled = 4194304,
        AdEnabledForFirstTimeUsers = 8388608,
        CrazyGamesAdsEnabled = 16777216,
        BoostersEnabledStandalone = 33554432,
        RewardedAdsEnabledStandalone = 67108864,
        InterstitalAdsEnabledStandalone = 134217728,
        PlayButtonAdsEnabledStandalone = 268435456,
        InterstitalAdsEnabledIOS = 536870912,
        RewardedAdsEnabledIOS = 1073741824,
        BoostersEnabledIOS = 2147483647
    }
}
