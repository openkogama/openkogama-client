using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public class CameraBoxColorsSettings : MonoBehaviour
    {
        [SerializeField]
        private CameraBoxSettings cameraBoxSettings;
        [SerializeField]
        private SettingsToggle colorsOnToggle;
        [SerializeField]
        private SettingsSlider postExposureSlider;
        [SerializeField]
        private SettingsInputFieldSlider postExposureInputField;
        [SerializeField]
        private SettingsSlider temperatureSlider;
        [SerializeField]
        private SettingsInputFieldSlider temperatureInputField;
        [SerializeField]
        private SettingsSlider saturationSlider;
        [SerializeField]
        private SettingsInputFieldSlider saturationInputField;
        [SerializeField]
        private SettingsSlider contrastSlider;
        [SerializeField]
        private SettingsInputFieldSlider contrastInputField;

        public static class DataKeys
        {
            public const string ColorsOn = "ppColorsOn";
            public const string PostExposure = "ppColorsPExp";
            public const string Temperature = "ppColorsTemp";
            public const string Saturation = "ppColorsSatur";
            public const string Contrast = "ppColorContr";
        }

        public static class DefaultValues
        {
            public const bool Colors = false;
            public const int PostExposure = 0;
            public const int Temperature = 0;
            public const int Saturation = 0;
            public const int Contrast = 0;
        }

        private static class MinMaxValues
        {
            public const int PostExposureMin = -15;
            public const int PostExposureMax = 15;
            public const int TemperatureMin = -100;
            public const int TemperatureMax = 100;
            public const int SaturationMin = -100;
            public const int SaturationMax = 100;
            public const int ContrastMin = -40;
            public const int ContrastMax = 100;
        }

        public CameraBoxColorsSettings() { }

        private void Start()
        {
            colorsOnToggle.Initialize(DataKeys.ColorsOn, (bool)cameraBoxSettings.GetSetting(DataKeys.ColorsOn, DefaultValues.Colors));
            int postExposure = (int)cameraBoxSettings.GetSetting(DataKeys.PostExposure, DefaultValues.PostExposure);
            postExposureSlider.Initialize(DataKeys.PostExposure, postExposure, MinMaxValues.PostExposureMin, MinMaxValues.PostExposureMax);
            postExposureInputField.Initialize(DataKeys.PostExposure, postExposure);
            int temperature = (int)cameraBoxSettings.GetSetting(DataKeys.Temperature, DefaultValues.Temperature);
            temperatureSlider.Initialize(DataKeys.Temperature, temperature, MinMaxValues.TemperatureMin, MinMaxValues.TemperatureMax);
            temperatureInputField.Initialize(DataKeys.Temperature, temperature);
            int saturation = (int)cameraBoxSettings.GetSetting(DataKeys.Saturation, DefaultValues.Saturation);
            saturationSlider.Initialize(DataKeys.Saturation, saturation, MinMaxValues.SaturationMin, MinMaxValues.SaturationMax);
            saturationInputField.Initialize(DataKeys.Saturation, saturation);
            int contrast = (int)cameraBoxSettings.GetSetting(DataKeys.Contrast, DefaultValues.Contrast);
            contrastSlider.Initialize(DataKeys.Contrast, contrast, MinMaxValues.ContrastMin, MinMaxValues.ContrastMax);
            contrastInputField.Initialize(DataKeys.Contrast, contrast);
        }

        public void OnSavePressed()
        {
            gameObject.SetActive(value: false);
        }

        public static void InitData(Dictionary<object, object> data)
        {
            data.TryAdd(DataKeys.ColorsOn, DefaultValues.Colors);
            data.TryAdd(DataKeys.PostExposure, DefaultValues.PostExposure);
            data.TryAdd(DataKeys.Temperature, DefaultValues.Temperature);
            data.TryAdd(DataKeys.Saturation, DefaultValues.Saturation);
            data.TryAdd(DataKeys.Contrast, DefaultValues.Contrast);
        }

        public static bool IsKey(string key)
        {
            return key == DataKeys.ColorsOn || key == DataKeys.PostExposure || key == DataKeys.Temperature || key == DataKeys.Saturation || key == DataKeys.Contrast;
        }

        public static object ValueToSend(string key, object value)
        {
            if (key == DataKeys.PostExposure || key == DataKeys.Temperature || key == DataKeys.Saturation || key == DataKeys.Contrast)
            {
                return Convert.ToInt32(value);
            }
            return value;
        }
    }
}
