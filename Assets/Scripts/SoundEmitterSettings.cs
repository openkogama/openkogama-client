using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;

public class SoundEmitterSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider volumeSlider;
    [SerializeField]
    private SettingsSlider pitchSlider;
    [SerializeField]
    private SettingsSlider rangeSlider;
    private Keys keys;

    private class Keys
    {
        private readonly string[] keys;

        public string this[Key key] { get => default; }

        public enum Key
        {
            volume = 0,
            pitch = 1,
            range = 2
        }

        public Keys() { }
    }

    public SoundEmitterSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
    public void OnSettingChanged(string key, int value) { }
    public void OnSettingChanged(string key, float value) { }
}
