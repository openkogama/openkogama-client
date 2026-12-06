using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public struct PostProcessingVignetteSettings
    {
        public readonly bool vignette;
        public readonly int intensity;
        public readonly int smoothness;
        public readonly int roundness;
        public readonly Color color;
        public readonly bool rounded;

        public PostProcessingVignetteSettings(Dictionary<object, object> data)
        {
            vignette = data.TryGetValue("ppVignOn", out var value) && (bool)value;
            intensity = data.GetValueOrDefault("ppVignInty", 0);
            smoothness = data.GetValueOrDefault("ppVignSmooth", 2);
            roundness = data.GetValueOrDefault("ppVignRness", 100);
            color = new Color(data.GetValueOrDefault("ppVignColR", 0f), data.GetValueOrDefault("ppVignColG", 0f), data.GetValueOrDefault("ppVignColB", 0f), 1f);
            rounded = data.TryGetValue("ppVignRnded", out var value2) && (bool)value2;
        }
    }
}
