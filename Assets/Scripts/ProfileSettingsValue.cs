using Assets.Scripts.ProfileSettings;
using System;
using MV.WorldObject.MetaData;
using UnityEngine;
using UnityEngine.UI;

public class ProfileSettingsValue : MonoBehaviour
{
    [SerializeField]
    private ProfileSettingKey profileSettingKey;
    private UnityEngine.UI.Text text;

    public ProfileSettingsValue() { }

    public void Start()
    {
        text = GetComponent<UnityEngine.UI.Text>();
        ProfileSettingsManager.ProfileSettingsChanged[profileSettingKey] = (Action<object>)Delegate.Combine(ProfileSettingsManager.ProfileSettingsChanged[profileSettingKey], new Action<object>(OnChange));
        OnChange(ProfileSettingsManager.GetSettingValue(profileSettingKey));
    }

    private void OnChange(object value)
    {
        string valueText = "";
        switch (profileSettingKey)
        {
        case ProfileSettingKey.TargetFrameRate:
            valueText = TM._(TargetFrameRateValueToString((TargetFrameRateValue)value));
            break;
        case ProfileSettingKey.TextureQuality:
            valueText = TM._(((TextureQualityLevel)value).ToString());
            break;
        case ProfileSettingKey.TextureFilter:
            valueText = TM._(((FilterMode)value).ToString());
            break;
        case ProfileSettingKey.AnistropicFiltering:
            valueText = ((AnistropicFilteringLevel)value).ToString();
            break;
        case ProfileSettingKey.AntiAliasing:
            valueText = ((AntiAliasingLevel)value).ToString();
            break;
        case ProfileSettingKey.LightQuality:
            valueText = TM._(((LightingQualityLevel)value).ToString());
            break;
        }
        text.text = valueText;
    }

    private string TargetFrameRateValueToString(TargetFrameRateValue value)
    {
        switch (value)
        {
        case TargetFrameRateValue.Unlimited:
            return TM._("Unlimited");
        case TargetFrameRateValue.SameAsScreenHz:
            return TM._("Match display");
        default:
            return "1/" + ProfileSettingsManager.TargetFrameRateToVSyncValue(value).ToString() + TM._(" of display");
        }
    }

    private void OnDestroy()
    {
        ProfileSettingsManager.ProfileSettingsChanged[profileSettingKey] = (Action<object>)Delegate.Remove(ProfileSettingsManager.ProfileSettingsChanged[profileSettingKey], new Action<object>(OnChange));
    }
}
