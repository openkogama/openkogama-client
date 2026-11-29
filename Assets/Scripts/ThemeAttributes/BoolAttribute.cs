using System;
using ThemeSettings;
using UnityEngine;

namespace ThemeAttributes
{
    [Serializable]
    public class BoolAttribute : NamedThemeAttribute<bool>
    {
        [Header("Dependencies")]
        [SerializeField]
        private Setter togglePrefab;

        public override object Data { get => default; }

        public abstract class Setter : MonoBehaviour
        {
            protected Setter() { }

            public abstract void Initialize(BoolAttribute attrib, Action<bool> onChange);
        }

        public BoolAttribute() { }

        public override void Initialize(SettingsWrapper settings, string key, int groups, Action<bool> onChange) { }
        protected override void OnSettingsChanged(bool value) { }
        public override RectTransform GetSettingsUIObject() { return default; }
    }
}
