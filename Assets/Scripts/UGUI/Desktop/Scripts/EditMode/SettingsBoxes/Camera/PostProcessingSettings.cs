using System;
using System.Collections.Generic;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public struct PostProcessingSettings
    {
        public PostProcessingColorSettings colorSettings;
        public PostProcessingBloomSettings bloomSettings;
        public PostProcessingAmbientOcclusionSettings ambientOcclusionSettings;
        public PostProcessingDepthOfFieldSettings depthOfFieldSettings;
        public PostProcessingVignetteSettings vignetteSettings;
        public PostProcessingGrainSettings grainSettings;
        public PostProcessingLensDistortionSettings lensDistortionSettings;

        public PostProcessingSettings(Dictionary<object, object> data)
        {
            colorSettings = new PostProcessingColorSettings(data);
            bloomSettings = new PostProcessingBloomSettings(data);
            ambientOcclusionSettings = new PostProcessingAmbientOcclusionSettings(data);
            depthOfFieldSettings = new PostProcessingDepthOfFieldSettings(data);
            vignetteSettings = new PostProcessingVignetteSettings(data);
            grainSettings = new PostProcessingGrainSettings(data);
            lensDistortionSettings = new PostProcessingLensDistortionSettings(data);
        }
    }
}
