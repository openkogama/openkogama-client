using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public class GlobalSoundEmitterSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider volumeSlider;
    [SerializeField]
    private SettingsSlider pitchSlider;
    private Keys keys;

    private class Keys
    {
        private readonly string[] keys;

        public string this[Key key] { get => default; }

        public enum Key
        {
            volume = 0,
            pitch = 1
        }

        public Keys() { }
    }

    public GlobalSoundEmitterSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
    public void OnSettingChanged(string key, int value) { }
    public void OnSettingChanged(string key, float value) { }
}
