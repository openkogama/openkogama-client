using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class PulseBoxSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider enabledSlider;
    [SerializeField]
    private SettingsInputFieldSlider enabledInputField;
    [SerializeField]
    private SettingsSlider disabledSlider;
    [SerializeField]
    private SettingsInputFieldSlider disabledInputField;

    public PulseBoxSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
}
