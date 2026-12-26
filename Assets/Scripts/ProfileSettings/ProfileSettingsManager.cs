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

        public static Dictionary<ProfileSettingKey, Action<object>> ProfileSettingsChanged = new Dictionary<ProfileSettingKey, Action<object>>
        {
            { ProfileSettingKey.MouseSensitivity, delegate { } },
            { ProfileSettingKey.TargetFrameRate, delegate { } },
            { ProfileSettingKey.TextureQuality, delegate { } },
            { ProfileSettingKey.TextureFilter, delegate { } },
            { ProfileSettingKey.AnistropicFiltering, delegate { } },
            { ProfileSettingKey.AntiAliasing, delegate { } },
            { ProfileSettingKey.LightQuality, delegate { } }
        };

        public static float mouseSensitivity = 50.5f;

        public static SettingsPlatform SettingsPlatform => TouchControls.Available ? SettingsPlatform.Touch : Application.platform == RuntimePlatform.WebGLPlayer ? SettingsPlatform.WebGL : SettingsPlatform.Standalone;
        public static TargetFrameRateValue TargetFrameRate { get; private set; }
        public static TextureQualityLevel TextureQualityLevel { get; private set; }
        public static FilterMode TextureFilter { get; private set; }
        public static AnistropicFilteringLevel AnistropicFilteringLevel { get; private set; }
        public static LightingQualityLevel LightQualityLevel { get; private set; }
        public static AntiAliasingLevel AntiAliasingLevel { get; private set; }

        static ProfileSettingsManager()
        {
            TargetFrameRate = TargetFrameRateValue.SameAsScreenHz;
            TextureQualityLevel = TextureQualityLevel.Low;
            TextureFilter = FilterMode.Point;
            AnistropicFilteringLevel = AnistropicFilteringLevel.x8;
            LightQualityLevel = LightingQualityLevel.Low;
            AntiAliasingLevel = AntiAliasingLevel.off;
        }

        public static void Init(ProfileSettingsState profileSettingsState)
        {
            mouseSensitivity = Convert.ToSingle(profileSettingsState.GetProfileSettingValue(SettingsPlatform, ProfileSettingKey.MouseSensitivity));
            TargetFrameRate = (TargetFrameRateValue)Convert.ToInt32(profileSettingsState.GetProfileSettingValue(SettingsPlatform, ProfileSettingKey.TargetFrameRate));
            TextureQualityLevel = (TextureQualityLevel)Convert.ToInt32(profileSettingsState.GetProfileSettingValue(SettingsPlatform, ProfileSettingKey.TextureQuality));
            TextureFilter = (FilterMode)Convert.ToInt32(profileSettingsState.GetProfileSettingValue(SettingsPlatform, ProfileSettingKey.TextureFilter));
            AnistropicFilteringLevel = (AnistropicFilteringLevel)Convert.ToInt32(profileSettingsState.GetProfileSettingValue(SettingsPlatform, ProfileSettingKey.AnistropicFiltering));
            AntiAliasingLevel = (AntiAliasingLevel)Convert.ToInt32(profileSettingsState.GetProfileSettingValue(SettingsPlatform, ProfileSettingKey.AntiAliasing));
            LightQualityLevel = (LightingQualityLevel)Convert.ToInt32(profileSettingsState.GetProfileSettingValue(SettingsPlatform, ProfileSettingKey.LightQuality));
            MVInputWrapper.MouseSensitivityModifier = CalculateMouseSensitivityFromValue(mouseSensitivity);
            MVGameControllerBase.MaterialLoader.SetTextureQuality(TextureQualityLevel);
            MVGameControllerBase.MaterialLoader.CubeModelMaterial.mainTexture.filterMode = TextureFilter;
            MVGameControllerBase.MaterialLoader.CubeModelMaterial.mainTexture.anisoLevel = AnisoLevelToInt(AnistropicFilteringLevel);
            SetFrameRateSetting(TargetFrameRate);
            SetLightQualitySetting(LightQualityLevel);
        }

        public static void InitTourist()
        {
            Init(new ProfileSettingsState());
        }

        public static object GetSettingValue(ProfileSettingKey profileSetting)
        {
            switch (profileSetting)
            {
            case ProfileSettingKey.MouseSensitivity:
                return mouseSensitivity;
            case ProfileSettingKey.TargetFrameRate:
                return TargetFrameRate;
            case ProfileSettingKey.TextureQuality:
                return TextureQualityLevel;
            case ProfileSettingKey.TextureFilter:
                return TextureFilter;
            case ProfileSettingKey.AnistropicFiltering:
                return AnistropicFilteringLevel;
            case ProfileSettingKey.AntiAliasing:
                return AntiAliasingLevel;
            case ProfileSettingKey.LightQuality:
                return LightQualityLevel;
            default:
                return null;
            }
        }

        public static void SetSettingValue(ProfileSettingKey profileSetting, object value)
        {
            MVGameControllerBase.OperationRequests.SetProfileSettings(profileSetting, value);
            switch (profileSetting)
            {
            case ProfileSettingKey.MouseSensitivity:
                mouseSensitivity = (float)value;
                MVInputWrapper.MouseSensitivityModifier = CalculateMouseSensitivityFromValue(mouseSensitivity);
                break;
            case ProfileSettingKey.TargetFrameRate:
                TargetFrameRate = (TargetFrameRateValue)value;
                SetFrameRateSetting(TargetFrameRate);
                break;
            case ProfileSettingKey.TextureQuality:
                TextureQualityLevel = (TextureQualityLevel)value;
                MVGameControllerBase.MaterialLoader.SetTextureQuality(TextureQualityLevel);
                break;
            case ProfileSettingKey.TextureFilter:
                TextureFilter = (FilterMode)value;
                MVGameControllerBase.MaterialLoader.CubeModelMaterial.mainTexture.filterMode = TextureFilter;
                break;
            case ProfileSettingKey.AnistropicFiltering:
                AnistropicFilteringLevel = (AnistropicFilteringLevel)value;
                MVGameControllerBase.MaterialLoader.CubeModelMaterial.mainTexture.anisoLevel = AnisoLevelToInt(AnistropicFilteringLevel);
                break;
            case ProfileSettingKey.AntiAliasing:
                AntiAliasingLevel = (AntiAliasingLevel)value;
                QualitySettings.antiAliasing = AntiAliasingLevelToInt(AntiAliasingLevel);
                break;
            case ProfileSettingKey.LightQuality:
                LightQualityLevel = (LightingQualityLevel)value;
                SetLightQualitySetting(LightQualityLevel);
                break;
            }
            ProfileSettingsChanged[profileSetting](value);
        }

        public static void ResetToDefaultValues()
        {
            MVGameControllerBase.OperationRequests.SetProfileSettings(ProfileSettingKey.ResetToDefaultValues, 0);
            Dictionary<ProfileSettingKey, object> defaultProfileSettingsValues = ProfileSettingsState.GetDefaultProfileSettingsValues(SettingsPlatform);
            mouseSensitivity = Convert.ToSingle(defaultProfileSettingsValues[ProfileSettingKey.MouseSensitivity]);
            TargetFrameRate = (TargetFrameRateValue)Convert.ToInt32(defaultProfileSettingsValues[ProfileSettingKey.TargetFrameRate]);
            TextureQualityLevel = (TextureQualityLevel)Convert.ToInt32(defaultProfileSettingsValues[ProfileSettingKey.TextureQuality]);
            TextureFilter = (FilterMode)Convert.ToInt32(defaultProfileSettingsValues[ProfileSettingKey.TextureFilter]);
            AnistropicFilteringLevel = (AnistropicFilteringLevel)Convert.ToInt32(defaultProfileSettingsValues[ProfileSettingKey.AnistropicFiltering]);
            AntiAliasingLevel = (AntiAliasingLevel)Convert.ToInt32(defaultProfileSettingsValues[ProfileSettingKey.AntiAliasing]);
            LightQualityLevel = (LightingQualityLevel)Convert.ToInt32(defaultProfileSettingsValues[ProfileSettingKey.LightQuality]);
            MVInputWrapper.MouseSensitivityModifier = CalculateMouseSensitivityFromValue(mouseSensitivity);
            MVGameControllerBase.MaterialLoader.SetTextureQuality(TextureQualityLevel);
            MVGameControllerBase.MaterialLoader.CubeModelMaterial.mainTexture.filterMode = TextureFilter;
            MVGameControllerBase.MaterialLoader.CubeModelMaterial.mainTexture.anisoLevel = AnisoLevelToInt(AnistropicFilteringLevel);
            SetFrameRateSetting(TargetFrameRate);
            SetLightQualitySetting(LightQualityLevel);
            for (ProfileSettingKey profileSettingKey = ProfileSettingKey.MouseSensitivity; profileSettingKey <= ProfileSettingKey.LightQuality; profileSettingKey++)
            {
                ProfileSettingsChanged[profileSettingKey](defaultProfileSettingsValues[profileSettingKey]);
            }
        }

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

        public static int AnisoLevelToInt(AnistropicFilteringLevel level)
        {
            switch (level)
            {
            case AnistropicFilteringLevel.x1:
                return 1;
            case AnistropicFilteringLevel.x2:
                return 2;
            case AnistropicFilteringLevel.x4:
                return 4;
            case AnistropicFilteringLevel.x8:
                return 8;
            case AnistropicFilteringLevel.x16:
                return 16;
            default:
                return 0;
            }
        }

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

        private static void SetFrameRateSetting(TargetFrameRateValue value)
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                QualitySettings.vSyncCount = value == TargetFrameRateValue.Low ? 2 : 1;
                Application.targetFrameRate = -1;
                return;
            }
            SetFrameRateDesktop(value);
        }

        private static void SetFrameRateDesktop(TargetFrameRateValue value)
        {
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = TargetFrameRateToVSyncValue(value);
        }

        private static void SetFrameRateTouch(TargetFrameRateValue value)
        {
            float num = (float)Screen.currentResolution.refreshRateRatio.value;
            if (value != TargetFrameRateValue.SameAsScreenHz)
            {
                num = TargetFrameRateToInt(value);
            }
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = (int)num;
        }

        private static void SetLightQualitySetting(LightingQualityLevel level)
        {
            switch (level)
            {
            case LightingQualityLevel.Low:
                QualitySettings.pixelLightCount = 1;
                QualitySettings.softParticles = false;
                QualitySettings.particleRaycastBudget = 4;
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.lodBias = 0.7f;
                break;
            case LightingQualityLevel.Medium:
                QualitySettings.pixelLightCount = 2;
                QualitySettings.softParticles = false;
                QualitySettings.particleRaycastBudget = 4;
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowResolution = ShadowResolution.Low;
                QualitySettings.shadowDistance = 40f;
                QualitySettings.shadowCascades = 2;
                QualitySettings.shadowCascade2Split = 0.333f;
                QualitySettings.lodBias = 1f;
                break;
            case LightingQualityLevel.High:
                QualitySettings.pixelLightCount = 4;
                QualitySettings.softParticles = true;
                QualitySettings.particleRaycastBudget = 16;
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.High;
                QualitySettings.shadowDistance = 80f;
                QualitySettings.shadowCascades = 4;
                QualitySettings.shadowCascade4Split = new Vector3(0.067f, 0.133f, 0.27f);
                QualitySettings.lodBias = 1.5f;
                break;
            }
        }
    }
}
