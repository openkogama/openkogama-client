using Assets.Scripts.ProfileSettings;
using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.UI;

public class ProfileSettingButton : MonoBehaviour
{
    [SerializeField]
    private ProfileSettingButtonType profileSettingButtonType;
    [SerializeField]
    private ProfileSettingKey profileSettingKey;
    private UnityEngine.UI.Button button;
    private bool isIncrease;
    private int minValue;
    private int maxValue;

    private enum ProfileSettingButtonType
    {
        Increase = 0,
        Decrease = 1
    }

    public ProfileSettingButton() { }

    private void Start()
    {
        button = GetComponent<UnityEngine.UI.Button>();
        isIncrease = profileSettingButtonType == ProfileSettingButtonType.Increase;
        minValue = 0;
        switch (profileSettingKey)
        {
        case ProfileSettingKey.TargetFrameRate:
            maxValue = Enum.GetValues(typeof(TargetFrameRateValue)).Length - 1;
            break;
        case ProfileSettingKey.TextureQuality:
            maxValue = Enum.GetValues(typeof(TextureQualityLevel)).Length - GetTextureQualityLimit();
            break;
        case ProfileSettingKey.TextureFilter:
            maxValue = Enum.GetValues(typeof(FilterMode)).Length - 1;
            break;
        case ProfileSettingKey.AnistropicFiltering:
            maxValue = Enum.GetValues(typeof(AnistropicFilteringLevel)).Length - 1;
            break;
        case ProfileSettingKey.AntiAliasing:
            maxValue = Enum.GetValues(typeof(AntiAliasingLevel)).Length - 1;
            break;
        case ProfileSettingKey.LightQuality:
            maxValue = Enum.GetValues(typeof(LightingQualityLevel)).Length - 1;
            break;
        default:
            maxValue = 1;
            break;
        }
        ProfileSettingsManager.ProfileSettingsChanged[profileSettingKey] = (Action<object>)Delegate.Combine(ProfileSettingsManager.ProfileSettingsChanged[profileSettingKey], new Action<object>(OnChange));
        OnChange(ProfileSettingsManager.GetSettingValue(profileSettingKey));
    }

    private int GetTextureQualityLimit()
    {
        return 2;
    }

    public void OnClick()
    {
        int value = (int)ProfileSettingsManager.GetSettingValue(profileSettingKey) + (isIncrease ? 1 : -1);
        value = Mathf.Clamp(value, minValue, maxValue);
        ProfileSettingsManager.SetSettingValue(profileSettingKey, ProfileSettingValueToObj(value));
    }

    private void OnChange(object value)
    {
        int num = (int)value;
        button.interactable = (isIncrease ? (num < maxValue) : (num > minValue));
    }

    private object ProfileSettingValueToObj(int value)
    {
        switch (profileSettingKey)
        {
        case ProfileSettingKey.TargetFrameRate:
            return (TargetFrameRateValue)value;
        case ProfileSettingKey.TextureQuality:
            return (TextureQualityLevel)value;
        case ProfileSettingKey.TextureFilter:
            return (FilterMode)value;
        case ProfileSettingKey.AnistropicFiltering:
            return (AnistropicFilteringLevel)value;
        case ProfileSettingKey.AntiAliasing:
            return (AntiAliasingLevel)value;
        case ProfileSettingKey.LightQuality:
            return (LightingQualityLevel)value;
        default:
            return "Error";
        }
    }

    private void OnDestroy()
    {
        ProfileSettingsManager.ProfileSettingsChanged[profileSettingKey] = (Action<object>)Delegate.Remove(ProfileSettingsManager.ProfileSettingsChanged[profileSettingKey], new Action<object>(OnChange));
    }
}
