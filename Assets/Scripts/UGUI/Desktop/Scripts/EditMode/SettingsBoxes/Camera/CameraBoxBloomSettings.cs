using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public class CameraBoxBloomSettings : MonoBehaviour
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
        private SettingsSlider softKneeSlider;
        [SerializeField]
        private SettingsInputFieldSlider softKneeInputField;
        [SerializeField]
        private SettingsSlider diffusionSlider;
        [SerializeField]
        private SettingsInputFieldSlider diffusionInputField;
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
            public const string BloomOn = "ppBloomOn";
            public const string Intensity = "ppBloomInty";
            public const string SoftKnee = "ppBloomSKnee";
            public const string Diffusion = "ppBloomDiff";
            public const string ColorR = "ppBloomColR";
            public const string ColorG = "ppBloomColG";
            public const string ColorB = "ppBloomColB";
        }

        public static class DefaultValues
        {
            public const bool BloomOn = false;
            public const int Intensity = 0;
            public const int SoftKnee = 5;
            public const int Diffusion = 7;
            public const float ColorR = 1f;
            public const float ColorG = 1f;
            public const float ColorB = 1f;
        }

        private static class MinMaxValues
        {
            public const int IntensityMin = 0;
            public const int IntensityMax = 7;
            public const int SoftKneeMin = 0;
            public const int SoftKneeMax = 10;
            public const int DiffusionMin = 1;
            public const int DiffusionMax = 10;
        }

        public CameraBoxBloomSettings() { }

        private void Start()
        {
            featureOnToggle.Initialize(DataKeys.BloomOn, (bool)cameraBoxSettings.GetSetting(DataKeys.BloomOn, DefaultValues.BloomOn));
            int intensity = (int)cameraBoxSettings.GetSetting(DataKeys.Intensity, DefaultValues.Intensity);
            intensitySlider.Initialize(DataKeys.Intensity, intensity, MinMaxValues.IntensityMin, MinMaxValues.IntensityMax);
            intensityInputField.Initialize(DataKeys.Intensity, intensity);
            int softKnee = (int)cameraBoxSettings.GetSetting(DataKeys.SoftKnee, DefaultValues.SoftKnee);
            softKneeSlider.Initialize(DataKeys.SoftKnee, softKnee, MinMaxValues.SoftKneeMin, MinMaxValues.SoftKneeMax);
            softKneeInputField.Initialize(DataKeys.SoftKnee, softKnee);
            int diffusion = (int)cameraBoxSettings.GetSetting(DataKeys.Diffusion, DefaultValues.Diffusion);
            diffusionSlider.Initialize(DataKeys.Diffusion, diffusion, MinMaxValues.DiffusionMin, MinMaxValues.DiffusionMax);
            diffusionInputField.Initialize(DataKeys.Diffusion, diffusion);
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
            data.TryAdd(DataKeys.BloomOn, DefaultValues.BloomOn);
            data.TryAdd(DataKeys.Intensity, DefaultValues.Intensity);
            data.TryAdd(DataKeys.SoftKnee, DefaultValues.SoftKnee);
            data.TryAdd(DataKeys.Diffusion, DefaultValues.Diffusion);
            data.TryAdd(DataKeys.ColorR, DefaultValues.ColorR);
            data.TryAdd(DataKeys.ColorG, DefaultValues.ColorG);
            data.TryAdd(DataKeys.ColorB, DefaultValues.ColorB);
        }

        public static bool IsKey(string key)
        {
            return key == DataKeys.BloomOn || key == DataKeys.Intensity || key == DataKeys.SoftKnee || key == DataKeys.Diffusion || key == DataKeys.ColorR || key == DataKeys.ColorG || key == DataKeys.ColorB;
        }

        public object ValueToSend(string key, object value)
        {
            if (key == DataKeys.Intensity || key == DataKeys.SoftKnee || key == DataKeys.Diffusion)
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
