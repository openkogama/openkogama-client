using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MessageBoxSettings : MonoBehaviour, IHandleSettingChanged
{
    private static readonly Vector2 NormalCanvasSize;
    private static readonly Vector2 ColorEditingCanvasSize;
    [Header("Base settings serialized fields")]
    [SerializeField]
    [Space(15f)]
    private SettingsBase settingsBase;
    [SerializeField]
    protected RectTransform canvas;
    [SerializeField]
    protected GameObject content;
    [SerializeField]
    protected GameObject colorPicker;
    [SerializeField]
    protected UnityEngine.UI.Text colorText;
    [SerializeField]
    protected Image colorPickerPreview;
    [SerializeField]
    protected SettingsSlider colorR;
    [SerializeField]
    protected SettingsSlider colorG;
    [SerializeField]
    protected SettingsSlider colorB;
    [SerializeField]
    protected SettingsSlider colorA;
    [SerializeField]
    [Space(15f)]
    private SettingsInputField messageInputField;
    [SerializeField]
    private SettingsTMPDropdown fontSelectionDropdown;
    [SerializeField]
    private SettingsInputFieldSlider fontSizeSlider;
    [SerializeField]
    private SettingsInputFieldSlider textThicknessSlider;
    [SerializeField]
    private SettingsInputFieldSlider bakgroundWidthSlider;
    [SerializeField]
    private SettingsInputFieldSlider textOutlineThicknessSlider;
    [SerializeField]
    private SettingsInputFieldSlider backgroundRadiusSlider;
    [SerializeField]
    private SettingsInputFieldSlider backgroundOutlineThicknessSlider;
    [SerializeField]
    private SettingsToggle billboardToggle;
    [SerializeField]
    private SettingsToggle textOutlineToggle;
    [SerializeField]
    private SettingsToggle textItalicToggle;
    [SerializeField]
    private SettingsToggle textUnderscoredToggle;
    [SerializeField]
    private SettingsToggle backgroundToggle;
    [SerializeField]
    private SettingsToggle backgroundOutlineToggle;
    [SerializeField]
    private Image textColorPreview;
    [SerializeField]
    private Image textOutlineColorPreview;
    [SerializeField]
    private Image backgroundColorPreview;
    [SerializeField]
    private Image backgroundOutlineColorPreview;
    [SerializeField]
    private TMPSettingsDropdownItemFont selectedFontItem;
    [SerializeField]
    private StreamedTextMeshProFontList fontList;
    private Dictionary<object, object> data;
    private string editingColorKey;
    private float[] color;

    public MessageBoxSettings() { }
    static MessageBoxSettings() { }

    public void Initialize(int woID, GameObject root)
    {
        settingsBase.Initialize(woID, root, MVWorldObjectDocumentationType.Text);
        Dictionary<object, object> dictionary2;
        if (woID == -1)
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add("text", "test");
            dictionary.Add("textSize", 0.2f);
            dictionary2 = dictionary;
        }
        else
        {
            dictionary2 = MVGameControllerBase.WOCM.GetWorldObjectClient(woID).Data;
            if (!dictionary2.ContainsKey("textSize"))
            {
                dictionary2["textSize"] = 0.2f;
            }
        }
        sizeSlider.Initialize("textSize", (float)dictionary2["textSize"], 0.1f, 0.4f);
        SetTextSize((float)dictionary2["textSize"]);
        inputField.Initialize("text", (string)dictionary2["text"]);
    }

    private Dictionary<object, object> ReadData(int woID) { return default; }

    public void OnSettingChanged(string key, object value)
    {
        if (key == "textSize")
        {
            float num = (float)Math.Round(Convert.ToDecimal(value), 1);
            SetTextSize(num);
            settingsBase.OnSettingChanged(key, num);
        }
        else
        {
            settingsBase.OnSettingChanged(key, value);
        }
    }

    private void UpdateUI() { }
    private static object RemoveQuadFromText(string key, object val) { return default; }
    public void OnColorPressed(string colorKey) { }
    public void OnColorEdited() { }
    private void UpdateColorPickerPreview() { }
}
