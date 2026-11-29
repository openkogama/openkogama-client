using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class WindTurbineSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider pitchSlider;
    [SerializeField]
    private SettingsInputFieldSlider pitchInputField;
    [SerializeField]
    private SettingsSlider powerSlider;
    [SerializeField]
    private SettingsInputFieldSlider powerInputField;

    public WindTurbineSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
}
