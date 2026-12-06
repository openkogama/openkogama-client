using System;
using ThemeSettings;
using UnityEngine;

namespace ThemeAttributes
{
    public abstract class ThemeAttribute
    {
        private SettingsWrapper themeSettings;
        protected const string valueOutOfBoundsMsg = "Theme attribute is out of expected range.";

        public string Key { get; private set; }
        public int Groups { get; private set; }
        public abstract object Data { get; }

        protected ThemeAttribute() { }

        public abstract RectTransform GetSettingsUIObject();
        public abstract void ApplyValue();

        protected virtual void Initialize(SettingsWrapper settings, string key, int groups)
        {
            Key = key;
            Groups = groups;
            themeSettings = settings;
            themeSettings.Add(this);
        }

        protected void UpdateSettings(string key, object value)
        {
            themeSettings.UpdateData(key, value);
        }
    }
}
