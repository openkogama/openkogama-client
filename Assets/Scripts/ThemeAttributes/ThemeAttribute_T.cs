using System;
using ThemeSettings;
using UnityEngine;

namespace ThemeAttributes
{
    public abstract class ThemeAttribute<T> : ThemeAttribute
    {
        [Header("Configuration")]
        [SerializeField]
        protected T value;
        protected Action<T> themeCallback;

        public T Value => value;

        public void SetDefault(T value)
        {
            this.value = value;
        }

        protected ThemeAttribute() { }

        public virtual void Initialize(SettingsWrapper settings, string key, int groups, Action<T> onChange)
        {
            base.Initialize(settings, key, groups);
            themeCallback = onChange;
        }

        protected abstract void OnSettingsChanged(T arg);

        public override void ApplyValue()
        {
            OnSettingsChanged(value);
        }
    }
}
