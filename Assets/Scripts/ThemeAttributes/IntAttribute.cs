using System;
using ThemeSettings;
using UnityEngine;

namespace ThemeAttributes
{
    [Serializable]
    public class IntAttribute : NamedThemeAttribute<int>
    {
        [SerializeField]
        private int min;
        [SerializeField]
        private int max;
        [Header("Dependencies")]
        [SerializeField]
        private Setter prefab;

        public override object Data { get => default; }
        public int Min { get => default; }
        public int Max { get => default; }

        public abstract class Setter : MonoBehaviour
        {
            protected Setter() { }

            public abstract void Initialize(IntAttribute attrib, Action<int> onChange);
        }

        public IntAttribute() { }

        public override void Initialize(SettingsWrapper settings, string key, int groups, Action<int> onChange) { }
        private int Constrain(int value) { return default; }
        protected override void OnSettingsChanged(int value) { }
        public override RectTransform GetSettingsUIObject() { return default; }
    }
}
