using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject.MetaData
{
    public class ProfileSettingsState
    {
        public Dictionary<SettingsPlatform, Dictionary<ProfileSettingKey, object>> ProfileSettingsData;

        public ProfileSettingsState()
        {
            ProfileSettingsData = new Dictionary<SettingsPlatform, Dictionary<ProfileSettingKey, object>>
            {
                { SettingsPlatform.Standalone, GetDefaultProfileSettingsValues(SettingsPlatform.Standalone) },
                { SettingsPlatform.WebGL, GetDefaultProfileSettingsValues(SettingsPlatform.WebGL) },
                { SettingsPlatform.Touch, GetDefaultProfileSettingsValues(SettingsPlatform.Touch) }
            };
        }

        public object GetProfileSettingValue(SettingsPlatform settingsPlatform, ProfileSettingKey key)
        {
            ProfileSettingsData[settingsPlatform].TryGetValue(key, out var value);
            return value;
        }

        public static Dictionary<ProfileSettingKey, object> GetDefaultProfileSettingsValues(SettingsPlatform platform)
        {
            switch (platform)
            {
            case SettingsPlatform.Standalone:
                return new Dictionary<ProfileSettingKey, object>
                {
                    { ProfileSettingKey.MouseSensitivity, 50.5f },
                    { ProfileSettingKey.TargetFrameRate, TargetFrameRateValue.SameAsScreenHz },
                    { ProfileSettingKey.TextureQuality, TextureQualityLevel.Medium },
                    { ProfileSettingKey.TextureFilter, FilterMode.Trilinear },
                    { ProfileSettingKey.AnistropicFiltering, AnistropicFilteringLevel.x16 },
                    { ProfileSettingKey.AntiAliasing, AntiAliasingLevel.x4 },
                    { ProfileSettingKey.LightQuality, LightingQualityLevel.High }
                };
            case SettingsPlatform.WebGL:
                return new Dictionary<ProfileSettingKey, object>
                {
                    { ProfileSettingKey.MouseSensitivity, 50.5f },
                    { ProfileSettingKey.TargetFrameRate, TargetFrameRateValue.SameAsScreenHz },
                    { ProfileSettingKey.TextureQuality, TextureQualityLevel.Medium },
                    { ProfileSettingKey.TextureFilter, FilterMode.Bilinear },
                    { ProfileSettingKey.AnistropicFiltering, AnistropicFilteringLevel.x8 },
                    { ProfileSettingKey.AntiAliasing, AntiAliasingLevel.x2 },
                    { ProfileSettingKey.LightQuality, LightingQualityLevel.Medium }
                };
            case SettingsPlatform.Touch:
                return new Dictionary<ProfileSettingKey, object>
                {
                    { ProfileSettingKey.MouseSensitivity, 50.5f },
                    { ProfileSettingKey.TargetFrameRate, TargetFrameRateValue.SameAsScreenHz },
                    { ProfileSettingKey.TextureQuality, TextureQualityLevel.Medium },
                    { ProfileSettingKey.TextureFilter, FilterMode.Bilinear },
                    { ProfileSettingKey.AnistropicFiltering, AnistropicFilteringLevel.x4 },
                    { ProfileSettingKey.AntiAliasing, AntiAliasingLevel.off },
                    { ProfileSettingKey.LightQuality, LightingQualityLevel.Low }
                };
            default:
                return new Dictionary<ProfileSettingKey, object>
                {
                    { ProfileSettingKey.MouseSensitivity, 50.5f },
                    { ProfileSettingKey.TargetFrameRate, TargetFrameRateValue.SameAsScreenHz },
                    { ProfileSettingKey.TextureQuality, TextureQualityLevel.Low },
                    { ProfileSettingKey.TextureFilter, FilterMode.Point },
                    { ProfileSettingKey.AnistropicFiltering, AnistropicFilteringLevel.off },
                    { ProfileSettingKey.AntiAliasing, AntiAliasingLevel.off },
                    { ProfileSettingKey.LightQuality, LightingQualityLevel.Low }
                };
            }
        }
    }
}
