using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public class CameraBoxDepthOfFieldSettings : MonoBehaviour
    {
        [SerializeField]
        private CameraBoxSettings cameraBoxSettings;
        [SerializeField]
        private SettingsToggle featureOnToggle;
        [SerializeField]
        private SettingsSlider focusDistanceSlider;
        [SerializeField]
        private SettingsInputFieldSlider focusDistanceInputField;
        [SerializeField]
        private SettingsSlider apertureSlider;
        [SerializeField]
        private SettingsInputFieldSlider apertureInputField;
        [SerializeField]
        private SettingsSlider focalLengthSlider;
        [SerializeField]
        private SettingsInputFieldSlider focalLengthInputField;
        [SerializeField]
        private SettingsSlider maxBlurSizeSlider;
        [SerializeField]
        private SettingsInputFieldSlider maxBlurSizeInputField;

        public static class DataKeys
        {
            public const string DepthOfFieldOn = "ppDofOn";
            public const string FocusDistance = "ppDofPFDist";
            public const string Aperture = "ppDofApert";
            public const string FocalLength = "ppDofFLen";
            public const string MaxBlurSize = "ppDofMBlur";
        }

        public static class DefaultValues
        {
            public const bool DepthOfField = false;
            public const int FocusDistance = 10;
            public const int Aperture = 56;
            public const int FocalLength = 50;
            public const int MaxBlurSize = 2;
        }

        private static class MinMaxValues
        {
            public const int FocusDistanceMin = 29;
            public const int FocusDistanceMax = 1500;
            public const int ApertureMin = 1;
            public const int ApertureMax = 320;
            public const int FocalLengthMin = 1;
            public const int FocalLengthMax = 300;
            public const int MaxBlurSizeMin = 1;
            public const int MaxBlurSizeMax = 4;
        }

        public CameraBoxDepthOfFieldSettings() { }

        private void Start()
        {
            featureOnToggle.Initialize(DataKeys.DepthOfFieldOn, (bool)cameraBoxSettings.GetSetting(DataKeys.DepthOfFieldOn, DefaultValues.DepthOfField));
            int focusDistance = (int)cameraBoxSettings.GetSetting(DataKeys.FocusDistance, DefaultValues.FocusDistance);
            focusDistanceSlider.Initialize(DataKeys.FocusDistance, focusDistance, MinMaxValues.FocusDistanceMin, MinMaxValues.FocusDistanceMax);
            focusDistanceInputField.Initialize(DataKeys.FocusDistance, focusDistance);
            int aperture = (int)cameraBoxSettings.GetSetting(DataKeys.Aperture, DefaultValues.Aperture);
            apertureSlider.Initialize(DataKeys.Aperture, aperture, MinMaxValues.ApertureMin, MinMaxValues.ApertureMax);
            apertureInputField.Initialize(DataKeys.Aperture, aperture);
            int focalLength = (int)cameraBoxSettings.GetSetting(DataKeys.FocalLength, DefaultValues.FocalLength);
            focalLengthSlider.Initialize(DataKeys.FocalLength, focalLength, MinMaxValues.FocalLengthMin, MinMaxValues.FocalLengthMax);
            focalLengthInputField.Initialize(DataKeys.FocalLength, focalLength);
            int maxBlurSize = (int)cameraBoxSettings.GetSetting(DataKeys.MaxBlurSize, DefaultValues.MaxBlurSize);
            maxBlurSizeSlider.Initialize(DataKeys.MaxBlurSize, maxBlurSize, MinMaxValues.MaxBlurSizeMin, MinMaxValues.MaxBlurSizeMax);
            maxBlurSizeInputField.Initialize(DataKeys.MaxBlurSize, maxBlurSize);
        }

        public void OnSavePressed()
        {
            gameObject.SetActive(value: false);
        }

        public static void InitData(Dictionary<object, object> data)
        {
            data.TryAdd(DataKeys.DepthOfFieldOn, DefaultValues.DepthOfField);
            data.TryAdd(DataKeys.FocusDistance, DefaultValues.FocusDistance);
            data.TryAdd(DataKeys.Aperture, DefaultValues.Aperture);
            data.TryAdd(DataKeys.FocalLength, DefaultValues.FocalLength);
            data.TryAdd(DataKeys.MaxBlurSize, DefaultValues.MaxBlurSize);
        }

        public static bool IsKey(string key)
        {
            return key == DataKeys.DepthOfFieldOn || key == DataKeys.FocusDistance || key == DataKeys.Aperture || key == DataKeys.FocalLength || key == DataKeys.MaxBlurSize;
        }

        public object ValueToSend(string key, object value)
        {
            if (key == DataKeys.FocusDistance || key == DataKeys.Aperture || key == DataKeys.FocalLength || key == DataKeys.MaxBlurSize)
            {
                return Convert.ToInt32(value);
            }
            return value;
        }
    }
}
