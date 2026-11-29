using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TimeTriggerSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider durationSlider;
    [SerializeField]
    private SettingsInputFieldSlider durationInputField;
    [SerializeField]
    private SettingsSlider delaySlider;
    [SerializeField]
    private SettingsInputFieldSlider delayInputField;

    public TimeTriggerSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
}
