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
    private bool round = true;
    [SerializeField]
    private string suffix;
    private string key;

    public InputField InputField => inputField;
    public Slider Slider => settingsSlider.slider;

    public SettingsInputFieldSlider() { }

    public void SetText(string text)
    {
        inputField.contentType = InputField.ContentType.Standard;
        inputField.text = text;
    }

    public void Initialize(string key, Dictionary<object, object> itemData, Func<string, ValueTuple<float, float>> minMaxFunc, float conversionValue = 1f)
    {
        ValueTuple<float, float> valueTuple = minMaxFunc(key);
        Initialize(key, itemData, valueTuple.Item1, valueTuple.Item2, conversionValue);
    }

    public void Initialize(string key, Dictionary<object, object> itemData, float min, float max, float conversionValue = 1f) { }

    public void Initialize(string key, float value)
    {
        this.key = key;
        inputField.text = GetInputFieldValue(value).ToString();
    }

    public void Initialize(string key, int value)
    {
        this.key = key;
        inputField.text = GetInputFieldValue(value).ToString();
    }

    private void Update()
    {
        if (inputField.isFocused)
        {
            MVInputWrapper.SuppressShortcutKeys();
        }
    }

    public void SliderValueChanged()
    {
        inputField.text = GetInputFieldValue(settingsSlider.slider.value).ToString();
        ValueChanged(inputField.text);
    }

    private static string ConvertFloatToString(float inputFieldValue) { return default; }

    public void InputFieldValueChanged()
    {
        float.TryParse(inputField.text, out var result);
        inputField.text = GetInputFieldValue(result).ToString();
        ValueChanged(inputField.text);
    }

    private float ConvertStringToFloat(string inputFieldText) { return default; }

    private void ValueChanged(string value)
    {
        float.TryParse(value, out var floatValue);
        string text = floatValue.ToString();
        if (text.Length > inputField.characterLimit)
        {
            text = text.Remove(inputField.characterLimit);
        }
        inputField.text = text;
        settingsSlider.slider.value = floatValue;
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IHandleSettingChanged handler, BaseEventData data) =>
        {
            handler.OnSettingChanged(key, floatValue);
        });
    }

    private void Reset()
    {
        inputField = GetComponent<InputField>();
    }

    private float GetInputFieldValue(float value)
    {
        float value2 = value;
        if (round)
        {
            value2 = Mathf.Round(value / settingsSlider.interval) * settingsSlider.interval;
        }
        return Mathf.Clamp(value2, settingsSlider.slider.minValue, settingsSlider.slider.maxValue);
    }
}
