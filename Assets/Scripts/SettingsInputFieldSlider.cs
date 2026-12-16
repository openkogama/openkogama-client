using System;
using System.Collections.Generic;
using System.Globalization;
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

    public void Initialize(string key, Dictionary<object, object> itemData, float min, float max, float conversionValue = 1f)
    {
        float num = conversionValue * (float)itemData[key];
        settingsSlider.Initialize(key, num, min, max);
        this.key = key;
        inputField.text = ConvertFloatToString(GetInputFieldValue(num));
    }

    public void Initialize(string key, float value)
    {
        this.key = key;
        inputField.text = ConvertFloatToString(GetInputFieldValue(value));
    }

    public void Initialize(string key, int value)
    {
        this.key = key;
        inputField.text = ConvertFloatToString(GetInputFieldValue(value));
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
        inputField.text = ConvertFloatToString(GetInputFieldValue(settingsSlider.slider.value));
        ValueChanged(inputField.text);
    }

    private static string ConvertFloatToString(float inputFieldValue)
    {
        return inputFieldValue.ToString(CultureInfo.InvariantCulture);
    }

    public void InputFieldValueChanged()
    {
        string text = inputField.text;
        if (text.EndsWith(".") || text.EndsWith(",") || text.Length == 0)
        {
            return;
        }
        float num = ConvertStringToFloat(text);
        if (!float.IsNaN(num))
        {
            inputField.text = ConvertFloatToString(GetInputFieldValue(num));
            ValueChanged(inputField.text);
        }
    }

    private float ConvertStringToFloat(string inputFieldText)
    {
        if (inputFieldText.Contains(","))
        {
            inputFieldText = inputFieldText.Replace(",", ".");
        }
        return Convert.ToSingle(inputFieldText, CultureInfo.InvariantCulture);
    }

    private void ValueChanged(string value)
    {
        float floatValue = ConvertStringToFloat(value);
        if (value.Length > inputField.characterLimit)
        {
            value = value.Remove(inputField.characterLimit);
        }
        string text = "";
        if (suffix != "")
        {
            text = " " + suffix;
        }
        inputField.text = value + text;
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
