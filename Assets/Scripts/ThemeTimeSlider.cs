using System;
using ThemeAttributes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ThemeTimeSlider : FloatAttribute.Setter, IHandleSettingChanged
{
    [SerializeField]
    private SettingsSlider slider;
    [SerializeField]
    private UnityEngine.UI.Text label;
    [SerializeField]
    private UnityEngine.UI.Text timeText;
    private Action<float> onChange;
    private bool initialized;

    public ThemeTimeSlider() { }

    public override void Initialize(FloatAttribute attrib, Action<float> onChange) { }
    public void OnSettingChanged(string key, object value) { }
}
