using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public class SettingsInputFieldSlider : MonoBehaviour
{
    [SerializeField]
    private InputField inputField;
    [SerializeField]
    private SettingsSlider settingsSlider;
    [SerializeField]
    private bool round;
    [SerializeField]
    private string suffix;
    private string key;

    public InputField InputField { get => default; }
    public Slider Slider { get => default; }

    public SettingsInputFieldSlider() { }

    public void SetText(string text) { }
    public void Initialize(string key, Dictionary<object, object> itemData, Func<string, ValueTuple<float, float>> minMaxFunc, float conversionValue = 1f) { }
    public void Initialize(string key, Dictionary<object, object> itemData, float min, float max, float conversionValue = 1f) { }
    public void Initialize(string key, float value) { }
    public void Initialize(string key, int value) { }
    private void Update() { }
    public void SliderValueChanged() { }
    private static string ConvertFloatToString(float inputFieldValue) { return default; }
    public void InputFieldValueChanged() { }
    private float ConvertStringToFloat(string inputFieldText) { return default; }
    private void ValueChanged(string value) { }
    private void Reset() { }
    private float GetInputFieldValue(float value) { return default; }
}
