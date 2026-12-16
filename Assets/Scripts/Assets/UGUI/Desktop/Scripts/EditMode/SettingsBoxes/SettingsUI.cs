using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.UGUI.Desktop.Scripts.EditMode.SettingsBoxes
{
    public abstract class SettingsUI : MonoBehaviour, IHandleSettingChanged
    {
        [Header("Base settings serialized fields")]
        [SerializeField]
        [Space(15f)]
        protected RectTransform canvas;
        [SerializeField]
        protected SettingsBase settingsBase;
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
        protected Dictionary<object, object> data;
        protected string editingColorKey = "";
        protected Dictionary<object, object> itemData;

        protected virtual Vector2 NormalEditingCanvasSize => new Vector2(600f, 860f);
        protected virtual Vector2 ColorEditingCanvasSize => new Vector2(800f, 750f);
        protected virtual Dictionary<object, object> DefaultItemData { get; set; }

        protected SettingsUI() { }

        public abstract void Initialize(int woID, GameObject root);
        protected abstract Dictionary<object, object> ReadWorldObjectItemData(Dictionary<object, object> woData);

        protected void InitializeSlider(SettingsSlider slider, string key, Func<string, ValueTuple<int, int>> minMax)
        {
            (int, int) tuple = minMax(key);
            slider.Initialize(key, (float)itemData[key], tuple.Item1, tuple.Item2);
        }

        public virtual void OnSettingChanged(string key, object value)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }
            if (key.Length > 5 && key.Substring(0, 5) == "color")
            {
                UpdateColorPickerPreview();
                return;
            }
            itemData[key] = value;
            settingsBase.OnSettingChanged("itemData", itemData);
        }

        public virtual void OnColorPressed(string colorKey)
        {
            Color color = itemData.GetColorOrDefault(colorKey, DefaultItemData.GetColorOrDefault(colorKey));
            colorR.Initialize("colorR", color.r, 0f, 1f);
            colorG.Initialize("colorG", color.g, 0f, 1f);
            colorB.Initialize("colorB", color.b, 0f, 1f);
            colorA.Initialize("colorA", color.a, 0f, 1f);
            colorPickerPreview.color = color;
            colorText.text = TM._(colorKey.AddSpacesToSentence());
            editingColorKey = colorKey;
            content.SetActive(value: false);
            colorPicker.SetActive(value: true);
            canvas.sizeDelta = ColorEditingCanvasSize;
        }

        private void UpdateColorPickerPreview()
        {
            colorPickerPreview.color = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
        }

        public virtual void OnColorEdited()
        {
            Color color = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
            itemData.SetColor(editingColorKey, color);
            settingsBase.OnSettingChanged("itemData", itemData);
            editingColorKey = "";
            content.SetActive(value: true);
            colorPicker.SetActive(value: false);
            canvas.sizeDelta = NormalEditingCanvasSize;
        }

        protected List<int> GetAcceptableIndexes(int size)
        {
            List<int> list = new List<int>(size);
            for (int i = 0; i < size; i++)
            {
                list.Add(i);
            }
            return list;
        }
    }
}
