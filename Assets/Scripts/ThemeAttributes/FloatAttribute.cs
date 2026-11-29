using System;
using ThemeSettings;
using UnityEngine;

namespace ThemeAttributes
{
    [Serializable]
    public class FloatAttribute : NamedThemeAttribute<float>
    {
        [SerializeField]
        private float min;
        [SerializeField]
        private float max;
        [Header("Dependencies")]
        [SerializeField]
        private Setter sliderPrefab;

        public override object Data { get => default; }
        public float Min { get => default; }
        public float Max { get => default; }

        public abstract class Setter : MonoBehaviour
        {
            protected Setter() { }

            public abstract void Initialize(FloatAttribute attrib, Action<float> onChange);
        }

        public FloatAttribute() { }

        public override void Initialize(SettingsWrapper settings, string key, int groups, Action<float> onChange) { }
        public float Constrain(float value) { return default; }
        protected override void OnSettingsChanged(float value) { }
        public override RectTransform GetSettingsUIObject() { return default; }
    }
}
