using System.Globalization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public class CameraBoxSettings : MonoBehaviour, IHandleSettingChanged
    {
        public const string DistanceToAvatarDataKey = "distanceToAvatar";
        public const string ForceFirstPersonDataKey = "forceFirstPersonCamera";
        [SerializeField]
        private SettingsBase settingsBase;
        [SerializeField]
        private SettingsSlider slider;
        [SerializeField]
        private SettingsInputFieldSlider inputField;
        [SerializeField]
        private SettingsToggle toggle;
        [SerializeField]
        private CameraBoxColorsSettings colorsSettings;
        [SerializeField]
        private CameraBoxBloomSettings bloomSettings;
        [SerializeField]
        private CameraBoxAmbientOcclusionSettings ambientOcclusionSettings;
        [SerializeField]
        private CameraBoxDepthOfFieldSettings depthOfFieldSettings;
        [SerializeField]
        private CameraBoxVignetteSettings vignetteSettings;
        [SerializeField]
        private CameraBoxGrainSettings grainSettings;
        [SerializeField]
        private CameraBoxLensDistortionSettings lensDistortionSettings;
        private int cameraWorldObjectID;
        private Dictionary<object, object> woData;

        public CameraBoxSettings() { }

        public void Initialize(int woID, GameObject root)
        {
            cameraWorldObjectID = woID;
            settingsBase.Initialize(woID, root, MVWorldObjectDocumentationType.CameraSettings);
            woData = InitData();
            slider.Initialize(DistanceToAvatarDataKey, Convert.ToSingle(woData[DistanceToAvatarDataKey], CultureInfo.InvariantCulture), 3f, 30f);
            inputField.Initialize(DistanceToAvatarDataKey, Convert.ToSingle(woData[DistanceToAvatarDataKey], CultureInfo.InvariantCulture));
            toggle.Initialize(ForceFirstPersonDataKey, (bool)woData[ForceFirstPersonDataKey]);
        }

        private Dictionary<object, object> InitData()
        {
            Dictionary<object, object> data = MVGameControllerBase.WOCM.GetWorldObjectClient(cameraWorldObjectID).Data;
            data.TryAdd(ForceFirstPersonDataKey, false);
            CameraBoxColorsSettings.InitData(data);
            CameraBoxBloomSettings.InitData(data);
            CameraBoxAmbientOcclusionSettings.InitData(data);
            CameraBoxDepthOfFieldSettings.InitData(data);
            CameraBoxVignetteSettings.InitData(data);
            CameraBoxGrainSettings.InitData(data);
            CameraBoxLensDistortionSettings.InitData(data);
            return data;
        }

        public void OnSettingChanged(string key, object value)
        {
            if (CameraBoxColorsSettings.IsKey(key))
            {
                value = CameraBoxColorsSettings.ValueToSend(key, value);
            }
            else if (CameraBoxBloomSettings.IsKey(key))
            {
                value = bloomSettings.ValueToSend(key, value);
            }
            else if (CameraBoxAmbientOcclusionSettings.IsKey(key))
            {
                value = ambientOcclusionSettings.ValueToSend(key, value);
            }
            else if (CameraBoxDepthOfFieldSettings.IsKey(key))
            {
                value = depthOfFieldSettings.ValueToSend(key, value);
            }
            else if (CameraBoxVignetteSettings.IsKey(key))
            {
                value = vignetteSettings.ValueToSend(key, value);
            }
            else if (CameraBoxGrainSettings.IsKey(key))
            {
                value = grainSettings.ValueToSend(key, value);
            }
            else if (CameraBoxLensDistortionSettings.IsKey(key))
            {
                value = lensDistortionSettings.ValueToSend(key, value);
            }
            else if (key != ForceFirstPersonDataKey)
            {
                value = Convert.ToSingle(value, CultureInfo.InvariantCulture);
            }
            settingsBase.OnSettingChanged(key, value);
        }

        public void OnColorSettingsOpen()
        {
            colorsSettings.gameObject.SetActive(true);
        }

        public void OnBloomSettingsOpen()
        {
            bloomSettings.gameObject.SetActive(true);
        }

        public void OnAmbientOcclusionSettingsOpen()
        {
            ambientOcclusionSettings.gameObject.SetActive(true);
        }

        public void OnDepthOfFieldSettingsOpen()
        {
            depthOfFieldSettings.gameObject.SetActive(true);
        }

        public void OnVignetteSettingsOpen()
        {
            vignetteSettings.gameObject.SetActive(true);
        }

        public void OnGrainSettingsOpen()
        {
            grainSettings.gameObject.SetActive(true);
        }

        public void OnLensDistortionSettingsOpen()
        {
            lensDistortionSettings.gameObject.SetActive(true);
        }

        public object GetSetting(string dataKey, object defaultVal)
        {
            if (woData.TryGetValue(dataKey, out object value))
            {
                return value;
            }
            return defaultVal;
        }
    }
}
