using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KillLimitSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider killLimitSlider;
    [SerializeField]
    private SettingsInputFieldSlider killLimitInputField;
    [SerializeField]
    private UnityEngine.UI.Text killLimitHeader;

    public KillLimitSettings() { }

    public void Initialize(int woID, GameObject root, string header) { }
    public void OnSettingChanged(string key, object value) { }
}
