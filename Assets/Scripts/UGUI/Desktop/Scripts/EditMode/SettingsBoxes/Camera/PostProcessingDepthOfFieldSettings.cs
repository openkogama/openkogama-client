using System;
using System.Collections.Generic;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public struct PostProcessingDepthOfFieldSettings
    {
        public readonly bool depthOfField;
        public readonly int focusDistance;
        public readonly int aperture;
        public readonly int focalLength;
        public readonly int maxBlurSize;

        public PostProcessingDepthOfFieldSettings(Dictionary<object, object> data) : this() { }
    }
}
