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

        public PostProcessingLensDistortionSettings(Dictionary<object, object> data) : this() { }
    }
}
