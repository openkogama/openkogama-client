using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WaterBoxSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider colorR;
    [SerializeField]
    private SettingsSlider colorG;
    [SerializeField]
    private SettingsSlider colorB;
    [SerializeField]
    private SettingsToggle toggle;
    [SerializeField]
    private Image preview;
    private float[] color;

    public WaterBoxSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
    private void UpdateWaterColor() { }
}
