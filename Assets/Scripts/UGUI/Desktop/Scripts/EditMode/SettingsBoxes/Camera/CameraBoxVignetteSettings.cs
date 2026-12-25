using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public class CameraBoxVignetteSettings : MonoBehaviour
    {
        [SerializeField]
        private CameraBoxSettings cameraBoxSettings;
        [SerializeField]
        private SettingsToggle featureOnToggle;
        [SerializeField]
        private SettingsSlider intensitySlider;
        [SerializeField]
        private SettingsInputFieldSlider intensityInputField;
        [SerializeField]
        private SettingsSlider smoothnessSlider;
        [SerializeField]
        private SettingsInputFieldSlider smoothnessInputField;
        [SerializeField]
        private SettingsSlider roundnessSlider;
        [SerializeField]
        private SettingsInputFieldSlider roundnessInputField;
        [SerializeField]
        private SettingsToggle roundedToggle;
        [SerializeField]
        private Image colorImage;
        [SerializeField]
        private GameObject colorPicker;
        [SerializeField]
        private Image colorPickerPreview;
        [SerializeField]
        private SettingsSlider colorR;
        [SerializeField]
        private SettingsSlider colorG;
        [SerializeField]
        private SettingsSlider colorB;

        public static class DataKeys
        {
            public const string VignetteOn = "ppVignOn";
            public const string Intensity = "ppVignInty";
            public const string Smoothness = "ppVignSmooth";
            public const string Roundness = "ppVignRness";
            public const string ColorR = "ppVignColR";
            public const string ColorG = "ppVignColG";
            public const string ColorB = "ppVignColB";
            public const string Rounded = "ppVignRnded";
        }

        public static class DefaultValues
        {
            public const bool VignetteOn = false;
            public const int Intensity = 0;
            public const int Smoothness = 2;
            public const int Roundness = 100;
            public const float ColorR = 0f;
            public const float ColorG = 0f;
            public const float ColorB = 0f;
            public const bool Rounded = false;
        }

        private static class MinMaxValues
        {
            public const int IntensityMin = 0;
            public const int IntensityMax = 100;
            public const int SmoothnessMin = 0;
            public const int SmoothnessMax = 100;
            public const int RoundnessMin = 0;
            public const int RoundnessMax = 100;
        }

        public CameraBoxVignetteSettings() { }

        private void Start()
        {
            featureOnToggle.Initialize(DataKeys.VignetteOn, (bool)cameraBoxSettings.GetSetting(DataKeys.VignetteOn, DefaultValues.VignetteOn));
            int intensity = (int)cameraBoxSettings.GetSetting(DataKeys.Intensity, DefaultValues.Intensity);
            intensitySlider.Initialize(DataKeys.Intensity, intensity, MinMaxValues.IntensityMin, MinMaxValues.IntensityMax);
            intensityInputField.Initialize(DataKeys.Intensity, intensity);
            int smoothness = (int)cameraBoxSettings.GetSetting(DataKeys.Smoothness, DefaultValues.Smoothness);
            smoothnessSlider.Initialize(DataKeys.Smoothness, smoothness, MinMaxValues.SmoothnessMin, MinMaxValues.SmoothnessMax);
            smoothnessInputField.Initialize(DataKeys.Smoothness, smoothness);
            int roundness = (int)cameraBoxSettings.GetSetting(DataKeys.Roundness, DefaultValues.Roundness);
            roundnessSlider.Initialize(DataKeys.Roundness, roundness, MinMaxValues.RoundnessMin, MinMaxValues.RoundnessMax);
            roundnessInputField.Initialize(DataKeys.Roundness, roundness);
            roundedToggle.Initialize(DataKeys.Rounded, (bool)cameraBoxSettings.GetSetting(DataKeys.Rounded, DefaultValues.Rounded));
            float r = (float)cameraBoxSettings.GetSetting(DataKeys.ColorR, DefaultValues.ColorR);
            float g = (float)cameraBoxSettings.GetSetting(DataKeys.ColorG, DefaultValues.ColorG);
            float b = (float)cameraBoxSettings.GetSetting(DataKeys.ColorB, DefaultValues.ColorB);
            colorImage.color = new Color(r, g, b);
        }

        public void OnSavePressed()
        {
            gameObject.SetActive(value: false);
        }

        public void OnColorPressed()
        {
            Color color = colorImage.color;
            colorR.Initialize(DataKeys.ColorR, color.r, 0f, 1f);
            colorG.Initialize(DataKeys.ColorG, color.g, 0f, 1f);
            colorB.Initialize(DataKeys.ColorB, color.b, 0f, 1f);
            colorPickerPreview.color = new Color(color.r, color.g, color.b);
            colorPicker.SetActive(true);
        }

        public void OnColorEdited()
        {
            colorImage.color = new Color(colorR.Value, colorG.Value, colorB.Value);
            colorPicker.SetActive(false);
        }

        public static void InitData(Dictionary<object, object> data)
        {
            data.TryAdd(DataKeys.VignetteOn, DefaultValues.VignetteOn);
            data.TryAdd(DataKeys.Intensity, DefaultValues.Intensity);
            data.TryAdd(DataKeys.Smoothness, DefaultValues.Smoothness);
            data.TryAdd(DataKeys.Roundness, DefaultValues.Roundness);
            data.TryAdd(DataKeys.Rounded, DefaultValues.Rounded);
            data.TryAdd(DataKeys.ColorR, DefaultValues.ColorR);
            data.TryAdd(DataKeys.ColorG, DefaultValues.ColorG);
            data.TryAdd(DataKeys.ColorB, DefaultValues.ColorB);
        }

        public static bool IsKey(string key)
        {
            return key == DataKeys.VignetteOn || key == DataKeys.Intensity || key == DataKeys.Smoothness || key == DataKeys.Roundness || key == DataKeys.Rounded || key == DataKeys.ColorR || key == DataKeys.ColorG || key == DataKeys.ColorB;
        }

        public object ValueToSend(string key, object value)
        {
            if (key == DataKeys.Intensity || key == DataKeys.Smoothness || key == DataKeys.Roundness)
            {
                return Convert.ToInt32(value);
            }
            if (key == DataKeys.ColorR || key == DataKeys.ColorG || key == DataKeys.ColorB)
            {
                colorPickerPreview.color = new Color(colorR.Value, colorG.Value, colorB.Value);
            }
            return value;
        }
    }
}
