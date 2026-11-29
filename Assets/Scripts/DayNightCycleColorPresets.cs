using System;
using System.Reflection;
using Borodar.FarlandSkies.CloudyCrownPro.DotParams;
using UnityEngine;

public class DayNightCycleColorPresets : ScriptableObject
{
    [SerializeField]
    private Preset[] presets;

    public int Length { get => default; }
    public Preset this[int i] { get => default; }

    [Serializable]
    public class Preset
    {
        [SerializeField]
        private string name;
        [SerializeField]
        private SkyParamsList skyParamList;
        [SerializeField]
        private CelestialParamsList sunParamsList;
        [SerializeField]
        private CelestialParamsList moonParamsList;
        [SerializeField]
        private StarsParamsList starsParamList;
        private bool initialized;

        public string Name { get => default; }
        public SkyParamsList Sky { get => default; }
        public CelestialParamsList Sun { get => default; }
        public CelestialParamsList Moon { get => default; }
        public StarsParamsList Stars { get => default; }
        public bool IsInitialized { get => default; }

        public Preset() { }

        public void Initialize() { }
        public void TranslateName() { }
        public void Cleanup() { }
        private void LanguageLoadedCallback() { }
    }

    public DayNightCycleColorPresets() { }

    protected void OnEnable() { }
    protected void OnDisable() { }
    protected void TranslatePresetNames() { }
}
