using System.Globalization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WorldObjectTypes.HoverCraft.Shared;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Vehicles
{
    public class HoverCraftSettings : VehicleBaseSettings, IHandleSettingChanged
    {
        public static readonly Vector2 NormalEditingCanvasSize = new Vector2(690f, 950f);
        private static readonly Vector2 ColorEditingCanvasSize = new Vector2(800f, 700f);
        public const string Health = "overrideHealth";
        public const string RandomLeaveVehicle = "randomLeaveVehicle";
        public const string Speed = "speed";
        public const string JumpHeight = "jumpHeight";
        public const string ThrustersOn = "thrustersOn";
        public const string TurningSpeed = "turningSpeed";
        public const string ThrustersSize = "thrustersSize";
        public const string ThrustersColor = "thrustersColor";
        [SerializeField]
        private SettingsSlider healthSlider;
        [SerializeField]
        private SettingsInputFieldSlider healthInputField;
        [SerializeField]
        private SettingsSlider randomLeaveVehicleSlider;
        [SerializeField]
        private SettingsInputFieldSlider randomLeaveVehicleInputField;
        [SerializeField]
        private SettingsSlider speedSlider;
        [SerializeField]
        private SettingsInputFieldSlider speedInputField;
        [SerializeField]
        private SettingsSlider jumpHeightSlider;
        [SerializeField]
        private SettingsInputFieldSlider jumpHeightInputField;
        [SerializeField]
        private SettingsSlider turningSpeedSlider;
        [SerializeField]
        private SettingsInputFieldSlider turningSpeedInputField;
        [SerializeField]
        private SettingsToggle enginesOnToggle;
        [SerializeField]
        private SettingsSlider thrustersSizeSlider;
        [SerializeField]
        private SettingsInputFieldSlider thrustersSizeInputField;
        [SerializeField]
        private Image thrustersColorImage1;
        [SerializeField]
        private Image thrustersColorImage2;
        [SerializeField]
        private Image thrustersColorImage3;
        [SerializeField]
        private Image thrustersColorImage4;
        [SerializeField]
        private GameObject colorPicker;
        [SerializeField]
        private Image colorPickerPreview;
        [SerializeField]
        private SettingsSlider thrustersColorR;
        [SerializeField]
        private SettingsSlider thrustersColorG;
        [SerializeField]
        private SettingsSlider thrustersColorB;
        [SerializeField]
        private SettingsSlider thrustersColorAlpha;
        private int editingThrusterColor = -1;
        public static readonly VehicleEnergyForVehicleSettingsConfig VehicleEnergyForVehicleSettingsConfig = new VehicleEnergyForVehicleSettingsConfig
        {
            storageMinValue = 10,
            storageMaxValue = 110,
            consumptionMinValue = 1,
            consumptionMaxValue = 15
        };

        protected override Vector2 DefaultCanvasSize => new Vector2(690f, 950f);

        public HoverCraftSettings() { }

        public override void Initialize(GameObject root)
        {
            healthSlider.Initialize(SettingsKey(Health), (float)bluePrintData[Health], 1f, 500f);
            healthInputField.Initialize(SettingsKey(Health), (float)bluePrintData[Health]);
            randomLeaveVehicleSlider.Initialize(SettingsKey(RandomLeaveVehicle), (float)bluePrintData[RandomLeaveVehicle], 0f, 100f);
            randomLeaveVehicleInputField.Initialize(SettingsKey(RandomLeaveVehicle), (float)bluePrintData[RandomLeaveVehicle]);
            speedSlider.Initialize(SettingsKey(Speed), (int)bluePrintData[Speed], 1, HoverCraftMotor.speedDragXZMap.Count);
            speedInputField.Initialize(SettingsKey(Speed), (int)bluePrintData[Speed]);
            jumpHeightSlider.Initialize(SettingsKey(JumpHeight), (float)bluePrintData[JumpHeight], 0f, 20f);
            jumpHeightInputField.Initialize(SettingsKey(JumpHeight), (float)bluePrintData[JumpHeight]);
            enginesOnToggle.Initialize(SettingsKey(ThrustersOn), (bool)bluePrintData[ThrustersOn]);
            turningSpeedSlider.Initialize(SettingsKey(TurningSpeed), (float)bluePrintData[TurningSpeed] * 10f, 5f, 60f);
            turningSpeedInputField.Initialize(SettingsKey(TurningSpeed), (float)bluePrintData[TurningSpeed] * 10f);
            thrustersSizeSlider.Initialize(SettingsKey(ThrustersSize), (float)bluePrintData[ThrustersSize] * 100f, 20f, 95f);
            thrustersSizeInputField.Initialize(SettingsKey(ThrustersSize), (float)bluePrintData[ThrustersSize] * 100f);
            ThrustersColor thrustersColor = ThrustersColorSerializer.Deserialize(bluePrintData);
            thrustersColorImage1.color = GetColorFromThrustersColor(thrustersColor, 0);
            thrustersColorImage2.color = GetColorFromThrustersColor(thrustersColor, 1);
            thrustersColorImage3.color = GetColorFromThrustersColor(thrustersColor, 2);
            thrustersColorImage4.color = GetColorFromThrustersColor(thrustersColor, 3);
        }

        public override Dictionary<object, object> FillDefaultBlueprintData()
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>
            {
                { Health, 150f },
                { RandomLeaveVehicle, 0f },
                { Speed, 8 },
                { JumpHeight, 4f },
                { ThrustersOn, true },
                { TurningSpeed, 3.4f },
                { ThrustersSize, 0.872f },
                { VehicleEnergyForVehicleSettings.VehicleEnergyOn, false },
                { VehicleEnergyForVehicleSettings.VehicleEnergyStorage, 55 },
                { VehicleEnergyForVehicleSettings.VehicleEnergyConsumption, 6 }
            };
            ThrustersColorSerializer.FillInData(dictionary, ThrustersColorSerializer.Serialize(HoverCraftVisualization.DefaultThrustersColor));
            return dictionary;
        }

        public override void BlueprintDataRetrieved()
        {
            if (!bluePrintData.ContainsKey(Health))
            {
                bluePrintData.Add(Health, 150f);
            }
            if (!bluePrintData.ContainsKey(RandomLeaveVehicle))
            {
                bluePrintData.Add(RandomLeaveVehicle, 0f);
            }
            if (!bluePrintData.ContainsKey(Speed))
            {
                bluePrintData.Add(Speed, 8);
            }
            if (!bluePrintData.ContainsKey(JumpHeight))
            {
                bluePrintData.Add(JumpHeight, 4f);
            }
            if (!bluePrintData.ContainsKey(ThrustersOn))
            {
                bluePrintData.Add(ThrustersOn, true);
            }
            if (!bluePrintData.ContainsKey(TurningSpeed))
            {
                bluePrintData.Add(TurningSpeed, 3.4f);
            }
            if (!bluePrintData.ContainsKey(ThrustersSize))
            {
                bluePrintData.Add(ThrustersSize, 0.872f);
            }
            if (!bluePrintData.ContainsKey(ThrustersColor))
            {
                ThrustersColorSerializer.FillInData(bluePrintData, ThrustersColorSerializer.Serialize(HoverCraftVisualization.DefaultThrustersColor));
            }
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyOn))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyOn, false);
            }
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyStorage))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyStorage, 55);
            }
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyConsumption))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyConsumption, 6);
            }
        }

        public override VehicleEnergyForVehicleSettingsConfig GetVehicleEnergySettingsConfig()
        {
            return VehicleEnergyForVehicleSettingsConfig;
        }

        private static Color GetColorFromThrustersColor(ThrustersColor thrustersColor, int pos)
        {
            float alpha = thrustersColor.alphas[pos].alpha;
            ColorRGB color = thrustersColor.colors[pos].color;
            return new Color(color.r, color.g, color.b, alpha);
        }

        public void OnSettingChanged(string key, object value)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }
            bool flag = false;
            if (key == SettingsKey(Health) || key == SettingsKey(RandomLeaveVehicle))
            {
                value = Convert.ToSingle(value, CultureInfo.InvariantCulture);
            }
            else if (key == SettingsKey(Speed))
            {
                value = Convert.ToInt32(value);
            }
            else if (key == SettingsKey(JumpHeight))
            {
                value = Convert.ToSingle(value, CultureInfo.InvariantCulture);
            }
            else if (key == SettingsKey(TurningSpeed))
            {
                value = Convert.ToSingle(value, CultureInfo.InvariantCulture) / 10f;
            }
            else if (key == SettingsKey(ThrustersSize))
            {
                value = Convert.ToSingle(value, CultureInfo.InvariantCulture) / 100f;
                flag = true;
            }
            else if (key == SettingsKey(ThrustersOn))
            {
                flag = true;
            }
            else
            {
                if (key == "colorR" || key == "colorG" || key == "colorB" || key == "alpha")
                {
                    if (editingThrusterColor >= 0 && editingThrusterColor < 4)
                    {
                        colorPickerPreview.color = new Color(thrustersColorR.Value, thrustersColorG.Value, thrustersColorB.Value, thrustersColorAlpha.Value);
                    }
                    return;
                }
                if (VehicleEnergyForVehicleSettings.IsKey(key))
                {
                    value = vehicleEnergyForVehicleSettings.ValueToSend(key, value);
                }
                else
                {
                    settingsBase.OnSettingChanged(key, value);
                }
            }
            MVGameControllerBase.OperationRequests.UpdateWorldObjectDataPartial(vehicleWoID, key, value);
            if (flag)
            {
                vehicleBase.OnDataUpdate();
            }
        }

        public void OnColorPressed(int pos)
        {
            ThrustersColor thrustersColor = ThrustersColorSerializer.Deserialize(bluePrintData);
            Color colorFromThrustersColor = GetColorFromThrustersColor(thrustersColor, pos);
            thrustersColorR.Initialize("colorR", colorFromThrustersColor.r, 0f, 1f);
            thrustersColorG.Initialize("colorG", colorFromThrustersColor.g, 0f, 1f);
            thrustersColorB.Initialize("colorB", colorFromThrustersColor.b, 0f, 1f);
            thrustersColorAlpha.Initialize("alpha", colorFromThrustersColor.a, 0f, 1f);
            colorPickerPreview.color = colorFromThrustersColor;
            editingThrusterColor = pos;
            SetCanvasSize(ColorEditingCanvasSize);
            colorPicker.SetActive(value: true);
        }

        public void OnColorEdited()
        {
            Image image = null;
            switch (editingThrusterColor)
            {
            case 0:
                image = thrustersColorImage1;
                break;
            case 1:
                image = thrustersColorImage2;
                break;
            case 2:
                image = thrustersColorImage3;
                break;
            case 3:
                image = thrustersColorImage4;
                break;
            }
            if (image == null)
            {
                return;
            }
            Color color = new Color(thrustersColorR.Value, thrustersColorG.Value, thrustersColorB.Value, thrustersColorAlpha.Value);
            image.color = color;
            ThrustersColor thrustersColor = ThrustersColorSerializer.Deserialize(bluePrintData);
            thrustersColor.alphas[editingThrusterColor] = new ThrustersColorAlphaKey
            {
                alpha = thrustersColorAlpha.Value,
                time = thrustersColor.alphas[editingThrusterColor].time
            };
            thrustersColor.colors[editingThrusterColor] = new ThrustersColorColorKey
            {
                color = new ColorRGB
                {
                    r = color.r,
                    g = color.g,
                    b = color.b
                },
                time = thrustersColor.colors[editingThrusterColor].time
            };
            foreach (KeyValuePair<object, object> item in ThrustersColorSerializer.Serialize(thrustersColor))
            {
                MVGameControllerBase.OperationRequests.UpdateWorldObjectDataPartial(vehicleWoID, SettingsKey(item.Key as string), item.Value);
            }
            vehicleBase.OnDataUpdate();
            editingThrusterColor = -1;
            SetCanvasSize(NormalEditingCanvasSize);
            colorPicker.SetActive(value: false);
        }
    }
}
