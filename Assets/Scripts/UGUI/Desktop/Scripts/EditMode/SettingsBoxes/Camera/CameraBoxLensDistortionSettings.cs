using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public class CameraBoxLensDistortionSettings : MonoBehaviour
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
        private SettingsSlider xMultiplierSlider;
        [SerializeField]
        private SettingsInputFieldSlider xMultiplierInputField;
        [SerializeField]
        private SettingsSlider yMultiplierSlider;
        [SerializeField]
        private SettingsInputFieldSlider yMultiplierInputField;

        public static class DataKeys
        {
            public const string LensDistortionOn = "ppLensDistOn";
            public const string Intensity = "ppLensDistInt";
            public const string XMultiplier = "ppLensDistXmult";
            public const string YMultiplier = "ppLensDistYmult";
        }

        public static class DefaultValues
        {
            public const bool LensDistortion = false;
            public const int Intensity = 0;
            public const int XMultiplier = 100;
            public const int YMultiplier = 100;
        }

        private static class MinMaxValues
        {
            public const int IntensityMin = -75;
            public const int IntensityMax = 75;
            public const int XMultiplierMin = 0;
            public const int XMultiplierMax = 100;
            public const int YMultiplierMin = 0;
            public const int YMultiplierMax = 100;
        }

        public CameraBoxLensDistortionSettings() { }

        private void Start()
        {
            featureOnToggle.Initialize(DataKeys.LensDistortionOn, (bool)cameraBoxSettings.GetSetting(DataKeys.LensDistortionOn, DefaultValues.LensDistortion));
            int intensity = (int)cameraBoxSettings.GetSetting(DataKeys.Intensity, DefaultValues.Intensity);
            intensitySlider.Initialize(DataKeys.Intensity, intensity, MinMaxValues.IntensityMin, MinMaxValues.IntensityMax);
            intensityInputField.Initialize(DataKeys.Intensity, intensity);
            int xMultiplier = (int)cameraBoxSettings.GetSetting(DataKeys.XMultiplier, DefaultValues.XMultiplier);
            xMultiplierSlider.Initialize(DataKeys.XMultiplier, xMultiplier, MinMaxValues.XMultiplierMin, MinMaxValues.XMultiplierMax);
            xMultiplierInputField.Initialize(DataKeys.XMultiplier, xMultiplier);
            int yMultiplier = (int)cameraBoxSettings.GetSetting(DataKeys.YMultiplier, DefaultValues.YMultiplier);
            yMultiplierSlider.Initialize(DataKeys.YMultiplier, yMultiplier, MinMaxValues.YMultiplierMin, MinMaxValues.YMultiplierMax);
            yMultiplierInputField.Initialize(DataKeys.YMultiplier, yMultiplier);
        }

        public void OnSavePressed()
        {
            gameObject.SetActive(value: false);
        }

        public static void InitData(Dictionary<object, object> data)
        {
            data.TryAdd(DataKeys.LensDistortionOn, DefaultValues.LensDistortion);
            data.TryAdd(DataKeys.Intensity, DefaultValues.Intensity);
            data.TryAdd(DataKeys.XMultiplier, DefaultValues.XMultiplier);
            data.TryAdd(DataKeys.YMultiplier, DefaultValues.YMultiplier);
        }

        public static bool IsKey(string key)
        {
            return key == DataKeys.LensDistortionOn || key == DataKeys.Intensity || key == DataKeys.XMultiplier || key == DataKeys.YMultiplier;
        }

        public object ValueToSend(string key, object value)
        {
            if (key == DataKeys.Intensity || key == DataKeys.XMultiplier || key == DataKeys.YMultiplier)
            {
                return Convert.ToInt32(value);
            }
            return value;
        }
    }
}
