using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public class CameraBoxGrainSettings : MonoBehaviour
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
        private SettingsSlider sizeSlider;
        [SerializeField]
        private SettingsInputFieldSlider sizeInputField;
        [SerializeField]
        private SettingsSlider luminanceContributionSlider;
        [SerializeField]
        private SettingsInputFieldSlider luminanceContributionInputField;

        public static class DataKeys
        {
            public const string GrainOn = "ppGrainOn";
            public const string Intensity = "ppGrainInt";
            public const string Size = "ppGrainSize";
            public const string LuminanceContribution = "ppGrainLumCon";
        }

        public static class DefaultValues
        {
            public const bool Grain = false;
            public const int Intensity = 0;
            public const int Size = 10;
            public const int LuminanceContribution = 8;
        }

        private static class MinMaxValues
        {
            public const int IntensityMin = 0;
            public const int IntensityMax = 100;
            public const int SizeMin = 3;
            public const int SizeMax = 30;
            public const int LuminanceContributionMin = 0;
            public const int LuminanceContributionMax = 10;
        }

        public CameraBoxGrainSettings() { }

        private void Start()
        {
            featureOnToggle.Initialize(DataKeys.GrainOn, (bool)cameraBoxSettings.GetSetting(DataKeys.GrainOn, DefaultValues.Grain));
            int intensity = (int)cameraBoxSettings.GetSetting(DataKeys.Intensity, DefaultValues.Intensity);
            intensitySlider.Initialize(DataKeys.Intensity, intensity, MinMaxValues.IntensityMin, MinMaxValues.IntensityMax);
            intensityInputField.Initialize(DataKeys.Intensity, intensity);
            int size = (int)cameraBoxSettings.GetSetting(DataKeys.Size, DefaultValues.Size);
            sizeSlider.Initialize(DataKeys.Size, size, MinMaxValues.SizeMin, MinMaxValues.SizeMax);
            sizeInputField.Initialize(DataKeys.Size, size);
            int luminanceContribution = (int)cameraBoxSettings.GetSetting(DataKeys.LuminanceContribution, DefaultValues.LuminanceContribution);
            luminanceContributionSlider.Initialize(DataKeys.LuminanceContribution, luminanceContribution, MinMaxValues.LuminanceContributionMin, MinMaxValues.LuminanceContributionMax);
            luminanceContributionInputField.Initialize(DataKeys.LuminanceContribution, luminanceContribution);
        }

        public void OnSavePressed()
        {
            gameObject.SetActive(value: false);
        }

        public static void InitData(Dictionary<object, object> data)
        {
            data.TryAdd(DataKeys.GrainOn, DefaultValues.Grain);
            data.TryAdd(DataKeys.Intensity, DefaultValues.Intensity);
            data.TryAdd(DataKeys.Size, DefaultValues.Size);
            data.TryAdd(DataKeys.LuminanceContribution, DefaultValues.LuminanceContribution);
        }

        public static bool IsKey(string key)
        {
            return key == DataKeys.GrainOn || key == DataKeys.Intensity || key == DataKeys.Size || key == DataKeys.LuminanceContribution;
        }

        public object ValueToSend(string key, object value)
        {
            if (key == DataKeys.Intensity || key == DataKeys.Size || key == DataKeys.LuminanceContribution)
            {
                return Convert.ToInt32(value);
            }
            return value;
        }
    }
}
