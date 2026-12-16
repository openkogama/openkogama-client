using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes
{
    public class RoundCubeSettings : MonoBehaviour, IHandleSettingChanged
    {
        [SerializeField]
        private SettingsBase settingsBase;
        [SerializeField]
        private SettingsSlider slider;
        [SerializeField]
        private InputField minutes;
        [SerializeField]
        private InputField seconds;

        public RoundCubeSettings() { }

        public void Initialize(int woID, GameObject root) { }

        public void OnSettingChanged(string key, object value)
        {
            settingsBase.OnSettingChanged(key, value);
        }

        public void SliderChanged() { }
        public void OnInputFieldChanged() { }
        private int GetMinutes(string value) { return default; }
        private int GetMinutes(int value) { return default; }
        private int GetSeconds(string value) { return default; }
        private int GetSeconds(int value) { return default; }
    }
}
