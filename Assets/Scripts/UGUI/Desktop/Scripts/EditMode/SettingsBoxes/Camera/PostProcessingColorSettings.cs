using System;
using System.Collections.Generic;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public struct PostProcessingColorSettings
    {
        public readonly bool colors;
        public readonly int postExposure;
        public readonly int temperature;
        public readonly int saturation;
        public readonly int contrast;

        public PostProcessingColorSettings(Dictionary<object, object> data)
        {
            colors = data.TryGetValue("ppColorsOn", out var value) && (bool)value;
            postExposure = data.GetValueOrDefault("ppColorsPExp", 0);
            temperature = data.GetValueOrDefault("ppColorsTemp", 0);
            saturation = data.GetValueOrDefault("ppColorsSatur", 0);
            contrast = data.GetValueOrDefault("ppColorContr", 0);
        }
    }
}
