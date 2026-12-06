using System;
using System.Collections.Generic;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public struct PostProcessingLensDistortionSettings
    {
        public readonly bool lensDistortion;
        public readonly int intensity;
        public readonly int xMultiplier;
        public readonly int yMultiplier;

        public PostProcessingLensDistortionSettings(Dictionary<object, object> data)
        {
            lensDistortion = data.TryGetValue("ppLensDistOn", out var value) && (bool)value;
            intensity = data.GetValueOrDefault("ppLensDistInt", 0);
            xMultiplier = data.GetValueOrDefault("ppLensDistXmult", 100);
            yMultiplier = data.GetValueOrDefault("ppLensDistYmult", 100);
        }
    }
}
