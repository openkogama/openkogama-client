using System;
using UnityEngine;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Vehicles
{
    public class VehicleEnergyForVehicleSettings : MonoBehaviour
    {
        public static readonly Vector2 VehicleEnergyEditingCanvasSize = new Vector2(800f, 700f);
        public const string VehicleEnergyOn = "vehicleEnergyUse";
        public const string VehicleEnergyStorage = "vehicleEnergyStorage";
        public const string VehicleEnergyConsumption = "vehicleEnergyConsumption";
        [SerializeField]
        private VehicleBaseSettings vehicleBaseSettings;
        [SerializeField]
        private SettingsToggle vehicleEnergyOnToggle;
        [SerializeField]
        private SettingsSlider storageSlider;
        [SerializeField]
        private SettingsInputFieldSlider storageInputField;
        [SerializeField]
        private SettingsSlider consumptionSlider;
        [SerializeField]
        private SettingsInputFieldSlider consumptionInputField;

        public VehicleEnergyForVehicleSettings() { }

        private void Start()
        {
            VehicleEnergyForVehicleSettingsConfig config = vehicleBaseSettings.GetVehicleEnergySettingsConfig();
            vehicleEnergyOnToggle.Initialize(VehicleBaseSettings.SettingsKey(VehicleEnergyOn), (bool)vehicleBaseSettings.GetBluePrintData(VehicleEnergyOn));
            int storage = (int)vehicleBaseSettings.GetBluePrintData(VehicleEnergyStorage);
            storageSlider.Initialize(VehicleBaseSettings.SettingsKey(VehicleEnergyStorage), storage, config.storageMinValue, config.storageMaxValue);
            storageInputField.Initialize(VehicleBaseSettings.SettingsKey(VehicleEnergyStorage), (float)storage);
            int consumption = (int)vehicleBaseSettings.GetBluePrintData(VehicleEnergyConsumption);
            consumptionSlider.Initialize(VehicleBaseSettings.SettingsKey(VehicleEnergyConsumption), consumption, config.consumptionMinValue, config.consumptionMaxValue);
            consumptionInputField.Initialize(VehicleBaseSettings.SettingsKey(VehicleEnergyConsumption), (float)consumption);
        }

        public void OnSavePressed()
        {
            gameObject.SetActive(false);
            vehicleBaseSettings.ResetCanvasSize();
        }

        public static bool IsKey(string key)
        {
            return key == VehicleBaseSettings.SettingsKey(VehicleEnergyOn) || key == VehicleBaseSettings.SettingsKey(VehicleEnergyStorage) || key == VehicleBaseSettings.SettingsKey(VehicleEnergyConsumption);
        }

        public object ValueToSend(string key, object value)
        {
            if (key == VehicleBaseSettings.SettingsKey(VehicleEnergyOn))
            {
                return value;
            }
            if (key == VehicleBaseSettings.SettingsKey(VehicleEnergyStorage) || key == VehicleBaseSettings.SettingsKey(VehicleEnergyConsumption))
            {
                return Convert.ToInt32(value);
            }
            return value;
        }
    }
}
