using Assets.Scripts.WorldObjectTypes.Costume;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Costume
{
    public class CostumeSettings : MonoBehaviour, IHandleSettingChanged
    {
        private static readonly Vector2 NormalEditingCanvasSize = new Vector2(570f, 945f);
        private static readonly Vector2 ColorEditingCanvasSize = new Vector2(800f, 700f);
        [SerializeField]
        private RectTransform canvas;
        [SerializeField]
        private SettingsBase settingsBase;
        [SerializeField]
        private SettingsInputField nameInputField;
        [SerializeField]
        private SettingsSlider healthSlider;
        [SerializeField]
        private SettingsInputFieldSlider healthInputSlider;
        [SerializeField]
        private SettingsSlider movementSpeedSlider;
        [SerializeField]
        private SettingsInputFieldSlider movementSpeedInputSlider;
        [SerializeField]
        private SettingsToggle playerInvisibleToggle;
        [SerializeField]
        private SettingsToggle playersCanCollideToggle;
        [SerializeField]
        private SettingsToggle trailToggle;
        [SerializeField]
        private SettingsSlider trailLengthSlider;
        [SerializeField]
        private SettingsInputFieldSlider trailLengthInputSlider;
        [SerializeField]
        private Image trailColorImage;
        [SerializeField]
        private GameObject colorPicker;
        [SerializeField]
        private Image colorPickerPreview;
        [SerializeField]
        private SettingsSlider colorR;
        [SerializeField]
        private SettingsSlider colorG;
        [SerializeField]
        private SettingsSlider colorB;
        [SerializeField]
        private SettingsSlider colorA;
        private Dictionary<object, object> data;
        private string editingColorKey = "";
        private Dictionary<object, object> itemData;

        public CostumeSettings() { }

        public void Initialize(int woID, GameObject root)
        {
            if (woID == -1)
            {
                data = CostumeData.DefaultData();
                itemData = (Dictionary<object, object>)data[MVPickupItemBase.ItemDataKey];
            }
            else
            {
                data = MVGameControllerBase.WOCM.GetWorldObjectClient(woID).Data;
                itemData = ReadWorldObjectItemData(data);
            }
            settingsBase.Initialize(woID, root, MVWorldObjectDocumentationType.Costume);
            ValueTuple<float, float> healthMinMax = CostumeData.MinMaxValue(CostumeData.Keys.Health);
            ValueTuple<float, float> movementSpeedMinMax = CostumeData.MinMaxValue(CostumeData.Keys.MovementSpeed);
            ValueTuple<float, float> trailLengthMinMax = CostumeData.MinMaxValue(CostumeData.Keys.TrailLength);
            nameInputField.Initialize(CostumeData.Keys.Name, (string)itemData[CostumeData.Keys.Name]);
            healthSlider.Initialize(CostumeData.Keys.Health, (float)itemData[CostumeData.Keys.Health], healthMinMax.Item1, healthMinMax.Item2);
            healthInputSlider.Initialize(CostumeData.Keys.Health, (float)itemData[CostumeData.Keys.Health]);
            movementSpeedSlider.Initialize(CostumeData.Keys.MovementSpeed, (float)itemData[CostumeData.Keys.MovementSpeed], movementSpeedMinMax.Item1, movementSpeedMinMax.Item2);
            movementSpeedInputSlider.Initialize(CostumeData.Keys.MovementSpeed, (float)itemData[CostumeData.Keys.MovementSpeed]);
            playerInvisibleToggle.Initialize(CostumeData.Keys.PlayerInvisible, (bool)itemData[CostumeData.Keys.PlayerInvisible]);
            playersCanCollideToggle.Initialize(CostumeData.Keys.PlayersCanCollide, (bool)itemData[CostumeData.Keys.PlayersCanCollide]);
            trailToggle.Initialize(CostumeData.Keys.TrailEnabled, (bool)itemData[CostumeData.Keys.TrailEnabled]);
            trailLengthSlider.Initialize(CostumeData.Keys.TrailLength, (float)itemData[CostumeData.Keys.TrailLength], trailLengthMinMax.Item1, trailLengthMinMax.Item2);
            trailLengthInputSlider.Initialize(CostumeData.Keys.TrailLength, (float)itemData[CostumeData.Keys.TrailLength]);
            trailColorImage.color = itemData.GetColor(CostumeData.Keys.TrailColor);
        }

        public void OnSettingChanged(string key, object value)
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
            settingsBase.OnSettingChanged(MVPickupItemBase.ItemDataKey, itemData);
        }

        private Dictionary<object, object> ReadWorldObjectItemData(Dictionary<object, object> woData)
        {
            Dictionary<object, object> result = CostumeData.DefaultItemData();
            if (!woData.ContainsKey(MVPickupItemBase.ItemDataKey))
            {
                woData.Add(MVPickupItemBase.ItemDataKey, itemData);
                return itemData;
            }
            Dictionary<object, object> storedData = (Dictionary<object, object>)woData[MVPickupItemBase.ItemDataKey];
            result[CostumeData.Keys.Name] = storedData.GetValueOrDefault(CostumeData.Keys.Name, (string)result[CostumeData.Keys.Name]);
            result[CostumeData.Keys.Health] = storedData.GetValueOrDefault(CostumeData.Keys.Health, (float)result[CostumeData.Keys.Health]);
            result[CostumeData.Keys.MovementSpeed] = storedData.GetValueOrDefault(CostumeData.Keys.MovementSpeed, (float)result[CostumeData.Keys.MovementSpeed]);
            result[CostumeData.Keys.TrailLength] = storedData.GetValueOrDefault(CostumeData.Keys.TrailLength, (float)result[CostumeData.Keys.TrailLength]);
            result[CostumeData.Keys.PlayerInvisible] = storedData.GetValueOrDefault(CostumeData.Keys.PlayerInvisible, (bool)result[CostumeData.Keys.PlayerInvisible]);
            result[CostumeData.Keys.PlayersCanCollide] = storedData.GetValueOrDefault(CostumeData.Keys.PlayersCanCollide, (bool)result[CostumeData.Keys.PlayersCanCollide]);
            result[CostumeData.Keys.TrailEnabled] = storedData.GetValueOrDefault(CostumeData.Keys.TrailEnabled, (bool)result[CostumeData.Keys.TrailEnabled]);
            result[CostumeData.Keys.TrailColor] = storedData.GetValueOrDefault(CostumeData.Keys.TrailColor, (float[])result[CostumeData.Keys.TrailColor]);
            return result;
        }

        public void OnColorPressed(string colorKey)
        {
            Color color = itemData.GetColorOrDefault(colorKey, CostumeData.DefaultColor(colorKey));
            colorR.Initialize("colorR", color.r, 0f, 1f);
            colorG.Initialize("colorG", color.g, 0f, 1f);
            colorB.Initialize("colorB", color.b, 0f, 1f);
            colorA.Initialize("colorA", color.a, 0f, 1f);
            colorPickerPreview.color = color;
            editingColorKey = colorKey;
            colorPicker.SetActive(true);
            canvas.sizeDelta = ColorEditingCanvasSize;
        }

        private void UpdateColorPickerPreview()
        {
            colorPickerPreview.color = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
        }

        public void OnColorEdited()
        {
            Color color = new Color(colorR.Value, colorG.Value, colorB.Value, colorA.Value);
            trailColorImage.color = color;
            itemData.SetColor(editingColorKey, color);
            settingsBase.OnSettingChanged(MVPickupItemBase.ItemDataKey, itemData);
            editingColorKey = "";
            colorPicker.SetActive(false);
            canvas.sizeDelta = NormalEditingCanvasSize;
        }
    }
}
