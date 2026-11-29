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

        public T Value { get => default; }

        protected ThemeAttribute() { }

        public virtual void Initialize(SettingsWrapper settings, string key, int groups, Action<T> onChange) { }
        protected abstract void OnSettingsChanged(T arg);
        public override void ApplyValue() { }
    }
}
