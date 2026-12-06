using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Camera
{
    public struct PostProcessingAmbientOcclusionSettings
    {
        public readonly bool ambientOcclusion;
        public readonly int intensity;
        public readonly int thickness;
        public readonly Color color;

        public PostProcessingAmbientOcclusionSettings(Dictionary<object, object> data)
        {
            ambientOcclusion = data.TryGetValue("ppAOOn", out var value) && (bool)value;
            intensity = data.GetValueOrDefault("ppAOInty", 0);
            thickness = data.GetValueOrDefault("ppAOThick", 1);
            color = new Color(data.GetValueOrDefault("ppAOColR", 0f), data.GetValueOrDefault("ppAOColG", 0f), data.GetValueOrDefault("ppAOColB", 0f), 1f);
        }
    }
}
