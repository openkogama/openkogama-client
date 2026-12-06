using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public struct PostProcessingBloomSettings
    {
        public readonly bool bloom;
        public readonly int intensity;
        public readonly int softKnee;
        public readonly int diffusion;
        public readonly Color color;

        public PostProcessingBloomSettings(Dictionary<object, object> data)
        {
            bloom = data.TryGetValue("ppBloomOn", out var value) && (bool)value;
            intensity = data.GetValueOrDefault("ppBloomInty", 0);
            softKnee = data.GetValueOrDefault("ppBloomSKnee", 5);
            diffusion = data.GetValueOrDefault("ppBloomDiff", 7);
            color = new Color(data.GetValueOrDefault("ppBloomColR", 1f), data.GetValueOrDefault("ppBloomColG", 1f), data.GetValueOrDefault("ppBloomColB", 1f), 1f);
        }
    }
}
