using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public class CameraBoxAmbientOcclusionSettings : MonoBehaviour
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
        private SettingsSlider thicknessSlider;
        [SerializeField]
        private SettingsInputFieldSlider thicknessInputField;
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
            public const string AmbientOcclusionOn = "ppAOOn";
            public const string Intensity = "ppAOInty";
            public const string Thickness = "ppAOThick";
            public const string ColorR = "ppAOColR";
            public const string ColorG = "ppAOColG";
            public const string ColorB = "ppAOColB";
        }

        public static class DefaultValues
        {
            public const bool AmbientOcclusionOn = false;
            public const int Intensity = 0;
            public const int Thickness = 1;
            public const float ColorR = 0f;
            public const float ColorG = 0f;
            public const float ColorB = 0f;
        }

        private static class MinMaxValues
        {
            public const int IntensityMin = 0;
            public const int IntensityMax = 15;
            public const int ThicknessMin = 1;
            public const int ThicknessMax = 10;
        }

        public CameraBoxAmbientOcclusionSettings() { }

        private void Start()
        {
            featureOnToggle.Initialize(DataKeys.AmbientOcclusionOn, (bool)cameraBoxSettings.GetSetting(DataKeys.AmbientOcclusionOn, DefaultValues.AmbientOcclusionOn));
            int intensity = (int)cameraBoxSettings.GetSetting(DataKeys.Intensity, DefaultValues.Intensity);
            intensitySlider.Initialize(DataKeys.Intensity, intensity, MinMaxValues.IntensityMin, MinMaxValues.IntensityMax);
            intensityInputField.Initialize(DataKeys.Intensity, intensity);
            int thickness = (int)cameraBoxSettings.GetSetting(DataKeys.Thickness, DefaultValues.Thickness);
            thicknessSlider.Initialize(DataKeys.Thickness, thickness, MinMaxValues.ThicknessMin, MinMaxValues.ThicknessMax);
            thicknessInputField.Initialize(DataKeys.Thickness, thickness);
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
            data.TryAdd(DataKeys.AmbientOcclusionOn, DefaultValues.AmbientOcclusionOn);
            data.TryAdd(DataKeys.Intensity, DefaultValues.Intensity);
            data.TryAdd(DataKeys.Thickness, DefaultValues.Thickness);
            data.TryAdd(DataKeys.ColorR, DefaultValues.ColorR);
            data.TryAdd(DataKeys.ColorG, DefaultValues.ColorG);
            data.TryAdd(DataKeys.ColorB, DefaultValues.ColorB);
        }

        public static bool IsKey(string key)
        {
            return key == DataKeys.AmbientOcclusionOn || key == DataKeys.Intensity || key == DataKeys.Thickness || key == DataKeys.ColorR || key == DataKeys.ColorG || key == DataKeys.ColorB;
        }

        public object ValueToSend(string key, object value)
        {
            if (key == DataKeys.Intensity || key == DataKeys.Thickness)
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
