using System.Collections.Generic;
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

        public void Initialize(int woID, GameObject root)
        {
            settingsBase.Initialize(woID, root, TM._("Rewarded ad requirement"));
            Dictionary<object, object> data = MVGameControllerBase.WOCM.GetWorldObjectClient(woID).Data;
            if (!data.ContainsKey(DataKey))
            {
                data[DataKey] = false;
            }
            toggle.Initialize(DataKey, (bool)data[DataKey]);
        }

        public void OnSettingChanged(string key, object value)
        {
            settingsBase.OnSettingChanged(key, value);
        }
    }
}
