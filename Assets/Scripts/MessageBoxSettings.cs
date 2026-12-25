using Assets.Scripts.WorldObjectTypes.MVTextMsg;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MessageBoxSettings : MonoBehaviour, IHandleSettingChanged
{
    private static readonly Vector2 NormalCanvasSize = new Vector2(1270f, 1070f);
    private static readonly Vector2 ColorEditingCanvasSize = new Vector2(800f, 750f);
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
    private string editingColorKey = "";
    private float[] color = new float[4];

    public MessageBoxSettings() { }

    public void Initialize(int woID, GameObject root)
    {
        settingsBase.Initialize(woID, root, MVWorldObjectDocumentationType.Text);
        if (woID == -1)
        {
            data = new Dictionary<object, object>(MvTextMsgData.DefaultData);
        }
        else
        {
            data = ReadData(woID);
        }
        messageInputField.Initialize(MvTextMsgData.Keys.TextKey, (string)data[MvTextMsgData.Keys.TextKey]);
        List<string> fontNames = fontList.GetFontNames();
        fontSelectionDropdown.Initialize(MvTextMsgData.Keys.FontSelectionKey, (int)data[MvTextMsgData.Keys.FontSelectionKey], fontNames.ToArray(), fontNames.ValidIndexes());
        fontSizeSlider.Initialize(MvTextMsgData.Keys.TextSizeKey, data, MvTextMsgData.MinValue(MvTextMsgData.Keys.TextSizeKey), MvTextMsgData.MaxValue(MvTextMsgData.Keys.TextSizeKey), MvTextMsgData.FontSizeConversion);
        textThicknessSlider.Initialize(MvTextMsgData.Keys.TextThicknessKey, data, MvTextMsgData.MinValue(MvTextMsgData.Keys.TextThicknessKey), MvTextMsgData.MaxValue(MvTextMsgData.Keys.TextThicknessKey));
        textOutlineThicknessSlider.Initialize(MvTextMsgData.Keys.TextOutlineThicknessKey, data, MvTextMsgData.MinValue(MvTextMsgData.Keys.TextOutlineThicknessKey), MvTextMsgData.MaxValue(MvTextMsgData.Keys.TextOutlineThicknessKey));
        bakgroundWidthSlider.Initialize(MvTextMsgData.Keys.BackgroundWidthKey, data, MvTextMsgData.MinValue(MvTextMsgData.Keys.BackgroundWidthKey), MvTextMsgData.MaxValue(MvTextMsgData.Keys.BackgroundWidthKey));
        backgroundRadiusSlider.Initialize(MvTextMsgData.Keys.BackgroundRadiusKey, data, MvTextMsgData.MinValue(MvTextMsgData.Keys.BackgroundRadiusKey), MvTextMsgData.MaxValue(MvTextMsgData.Keys.BackgroundRadiusKey));
        backgroundOutlineThicknessSlider.Initialize(MvTextMsgData.Keys.BackgroundOutlineThicknessKey, data, MvTextMsgData.MinValue(MvTextMsgData.Keys.BackgroundOutlineThicknessKey), MvTextMsgData.MaxValue(MvTextMsgData.Keys.BackgroundOutlineThicknessKey));
        billboardToggle.Initialize(MvTextMsgData.Keys.BillboardToggleKey, (bool)data[MvTextMsgData.Keys.BillboardToggleKey]);
        textOutlineToggle.Initialize(MvTextMsgData.Keys.TextOutlineToggleKey, (bool)data[MvTextMsgData.Keys.TextOutlineToggleKey]);
        textItalicToggle.Initialize(MvTextMsgData.Keys.TextItalicToggleKey, (bool)data[MvTextMsgData.Keys.TextItalicToggleKey]);
        textUnderscoredToggle.Initialize(MvTextMsgData.Keys.TextUnderscoredToggleKey, (bool)data[MvTextMsgData.Keys.TextUnderscoredToggleKey]);
        backgroundToggle.Initialize(MvTextMsgData.Keys.BackgroundToggleKey, (bool)data[MvTextMsgData.Keys.BackgroundToggleKey]);
        backgroundOutlineToggle.Initialize(MvTextMsgData.Keys.BackgroundOutlineToggleKey, (bool)data[MvTextMsgData.Keys.BackgroundOutlineToggleKey]);
        textColorPreview.color = data.GetColor(MvTextMsgData.Keys.TextColorKey);
        textOutlineColorPreview.color = data.GetColor(MvTextMsgData.Keys.TextOutlineColorKey);
        backgroundColorPreview.color = data.GetColor(MvTextMsgData.Keys.BackgroundColorKey);
        backgroundOutlineColorPreview.color = data.GetColor(MvTextMsgData.Keys.BackgroundOutlineColorKey);
        UpdateUI();
    }

    private Dictionary<object, object> ReadData(int woID)
    {
        Dictionary<object, object> woData = MVGameControllerBase.WOCM.GetWorldObjectClient(woID).Data;
        int version = woData.GetValueOrDefault(MvTextMsgData.Keys.VersionKey, 1);
        woData[MvTextMsgData.Keys.VersionKey] = version;
        foreach (object key in MvTextMsgData.DefaultData.Keys)
        {
            woData.TryAdd(key, MvTextMsgData.DefaultData[key]);
        }
        List<string> migratedKeys = MvTextMsgData.GetMigratedDataKeysBasedOnVersion(version);
        if (migratedKeys != null)
        {
            woData[MvTextMsgData.Keys.VersionKey] = MvTextMsgData.LatestVersion;
            foreach (string migratedKey in migratedKeys)
            {
                settingsBase.OnSettingChanged(migratedKey, woData[migratedKey]);
            }
        }
        return woData;
    }

    public void OnSettingChanged(string key, object value)
    {
        if (string.IsNullOrEmpty(key))
        {
            return;
        }
        if (key.Length == 6 && key.Substring(0, 5) == "color")
        {
            UpdateColorPickerPreview();
            return;
        }
        if (key == MvTextMsgData.Keys.TextSizeKey)
        {
            settingsBase.OnSettingChanged(key, (float)value / MvTextMsgData.FontSizeConversion);
            return;
        }
        value = RemoveQuadFromText(key, value);
        data[key] = value;
        UpdateUI();
        settingsBase.OnSettingChanged(key, value);
    }

    private void UpdateUI()
    {
        selectedFontItem.SetIndex((int)data[MvTextMsgData.Keys.FontSelectionKey]);
        bool textOutline = (bool)data[MvTextMsgData.Keys.TextOutlineToggleKey];
        bool background = (bool)data[MvTextMsgData.Keys.BackgroundToggleKey];
        bool backgroundOutline = (bool)data[MvTextMsgData.Keys.BackgroundOutlineToggleKey];
        textOutlineThicknessSlider.transform.parent.gameObject.SetActive(textOutline);
        textOutlineColorPreview.transform.parent.parent.gameObject.SetActive(textOutline);
        bakgroundWidthSlider.transform.parent.gameObject.SetActive(background);
        backgroundRadiusSlider.transform.parent.gameObject.SetActive(background);
        backgroundOutlineToggle.gameObject.SetActive(background);
        backgroundOutlineThicknessSlider.transform.parent.gameObject.SetActive(background && backgroundOutline);
        backgroundColorPreview.transform.parent.parent.gameObject.SetActive(background);
        backgroundOutlineColorPreview.transform.parent.parent.gameObject.SetActive(background && backgroundOutline);
    }

    private static object RemoveQuadFromText(string key, object val)
    {
        if (key == MvTextMsgData.Keys.TextKey && val is string text)
        {
            string lowerText = text.ToLower();
            if (lowerText.Contains("<quad"))
            {
                int startIndex = lowerText.IndexOf("<quad", StringComparison.Ordinal);
                int endIndex = lowerText.IndexOf(">", startIndex, StringComparison.Ordinal);
                if (endIndex < 0)
                {
                    return text.Substring(0, startIndex);
                }
                return text.Substring(0, startIndex) + text.Substring(endIndex + 1);
            }
        }
        return val;
    }

    public void OnColorPressed(string colorKey)
    {
        Color colorValue = data.GetColorOrDefault(colorKey, MvTextMsgData.DefaultData.GetColor(colorKey));
        colorR.Initialize("colorR", colorValue.r, 0f, 1f);
        colorG.Initialize("colorG", colorValue.g, 0f, 1f);
        colorB.Initialize("colorB", colorValue.b, 0f, 1f);
        colorA.Initialize("colorA", colorValue.a, 0f, 1f);
        colorPickerPreview.color = colorValue;
        string title = colorKey.AddSpacesToSentence();
        title = title.Substring(0, 1).ToUpper() + title.Substring(1);
        colorText.text = TM._(title);
        content.SetActive(false);
        colorPicker.SetActive(true);
        canvas.sizeDelta = ColorEditingCanvasSize;
        editingColorKey = colorKey;
    }

    public void OnColorEdited()
    {
        Image image;
        switch (editingColorKey)
        {
        case MvTextMsgData.Keys.TextOutlineColorKey:
            image = textOutlineColorPreview;
            break;
        case MvTextMsgData.Keys.BackgroundColorKey:
            image = backgroundColorPreview;
            break;
        case MvTextMsgData.Keys.BackgroundOutlineColorKey:
            image = backgroundOutlineColorPreview;
            break;
        default:
            image = textColorPreview;
            break;
        }
        Color colorValue = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
        image.color = colorValue;
        content.SetActive(true);
        colorPicker.SetActive(false);
        canvas.sizeDelta = NormalCanvasSize;
        data.SetColor(editingColorKey, colorValue);
        settingsBase.OnSettingChanged(editingColorKey, new float[4] { colorValue.r, colorValue.g, colorValue.b, colorValue.a });
        editingColorKey = "";
    }

    private void UpdateColorPickerPreview()
    {
        Color colorValue = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
        colorPickerPreview.color = colorValue;
        settingsBase.OnSettingChanged(editingColorKey, new float[4] { colorValue.r, colorValue.g, colorValue.b, colorValue.a });
    }
}
