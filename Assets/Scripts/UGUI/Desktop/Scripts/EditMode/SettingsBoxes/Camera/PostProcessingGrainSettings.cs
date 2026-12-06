using System;
using System.Collections.Generic;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public struct PostProcessingGrainSettings
    {
        public readonly bool grain;
        public readonly int intensity;
        public readonly int size;
        public readonly int luminanceContribution;

        public PostProcessingGrainSettings(Dictionary<object, object> data)
        {
            grain = data.TryGetValue("ppGrainOn", out var value) && (bool)value;
            intensity = data.GetValueOrDefault("ppGrainInt", 0);
            size = data.GetValueOrDefault("ppGrainSize", 10);
            luminanceContribution = data.GetValueOrDefault("ppGrainLumCon", 8);
        }
    }
}
