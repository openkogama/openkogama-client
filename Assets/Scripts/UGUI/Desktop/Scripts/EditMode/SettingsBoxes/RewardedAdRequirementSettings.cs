using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes
{
    public class RewardedAdRequirementSettings : MonoBehaviour, IHandleSettingChanged
    {
        public const string DataKey = "rewardedAd";
        [SerializeField]
        private SettingsBase settingsBase;
        [SerializeField]
        private SettingsToggle toggle;

        public RewardedAdRequirementSettings() { }

        public void Initialize(int woID, GameObject root) { }

        public void OnSettingChanged(string key, object value)
        {
            settingsBase.OnSettingChanged(key, value);
        }
    }
}
