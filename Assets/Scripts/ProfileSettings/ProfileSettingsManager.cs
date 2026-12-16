using System;
using System.Collections.Generic;
using MV.WorldObject.MetaData;
using UnityEngine;

namespace Assets.Scripts.ProfileSettings
{
    public static class ProfileSettingsManager
    {
        private const float mouseSenseMinModifier = 10f;
        private const float mouseSenseMaxModifier = 10f;
        public static Dictionary<ProfileSettingKey, Action<object>> ProfileSettingsChanged;
        public static float mouseSensitivity;

        public static SettingsPlatform SettingsPlatform { get => default; }
        public static TargetFrameRateValue TargetFrameRate { get; private set; }
        public static TextureQualityLevel TextureQualityLevel { get; private set; }
        public static FilterMode TextureFilter { get; private set; }
        public static AnistropicFilteringLevel AnistropicFilteringLevel { get; private set; }
        public static LightingQualityLevel LightQualityLevel { get; private set; }
        public static AntiAliasingLevel AntiAliasingLevel { get; private set; }

        static ProfileSettingsManager() { }

        public static void Init(ProfileSettingsState profileSettingsState) { }
        public static void InitTourist() { }
        public static object GetSettingValue(ProfileSettingKey profileSetting) { return default; }
        public static void SetSettingValue(ProfileSettingKey profileSetting, object value) { }
        public static void ResetToDefaultValues() { }

        public static int TargetFrameRateToInt(TargetFrameRateValue value)
        {
            switch (value)
            {
            case TargetFrameRateValue.Unlimited:
                return -1;
            case TargetFrameRateValue.Low:
                return 30;
            case TargetFrameRateValue.Medium:
                return 60;
            case TargetFrameRateValue.High:
                return 120;
            default:
                return -1;
            }
        }

        public static int TargetFrameRateToVSyncValue(TargetFrameRateValue value)
        {
            switch (value)
            {
            case TargetFrameRateValue.Unlimited:
                return 0;
            case TargetFrameRateValue.Low:
                return 4;
            case TargetFrameRateValue.Medium:
                return 3;
            case TargetFrameRateValue.High:
                return 2;
            default:
                return 1;
            }
        }

        public static int AnisoLevelToInt(AnistropicFilteringLevel level) { return default; }

        private static int AntiAliasingLevelToInt(AntiAliasingLevel level)
        {
            switch (level)
            {
            case AntiAliasingLevel.off:
                return 0;
            case AntiAliasingLevel.x2:
                return 2;
            case AntiAliasingLevel.x4:
                return 4;
            case AntiAliasingLevel.x8:
                return 8;
            default:
                return 0;
            }
        }

        private static float CalculateMouseSensitivityFromValue(float value)
        {
            if (value < 50.5f)
            {
                return 1f / ((1f - value / 50.5f) * 9f + 1f);
            }
            if (value > 50.5f)
            {
                return (value - 50.5f) / 50.5f * 9f + 1f;
            }
            return 1f;
        }

        private static void SetFrameRateSetting(TargetFrameRateValue value) { }
        private static void SetFrameRateDesktop(TargetFrameRateValue value) { }
        private static void SetFrameRateTouch(TargetFrameRateValue value) { }
        private static void SetLightQualitySetting(LightingQualityLevel level) { }
    }
}
