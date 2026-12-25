using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Vehicles
{
    public class HamsterWheelSettings : VehicleBaseSettings, IHandleSettingChanged
    {
        public static readonly VehicleEnergyForVehicleSettingsConfig VehicleEnergyForVehicleSettingsConfig = new VehicleEnergyForVehicleSettingsConfig
        {
            storageMinValue = 10,
            storageMaxValue = 75,
            consumptionMinValue = 2,
            consumptionMaxValue = 11
        };

        protected override Vector2 DefaultCanvasSize
        {
            get => new Vector2(689.5f, 600f);
        }

        public HamsterWheelSettings() { }

        public override void Initialize(GameObject root) { }

        public override Dictionary<object, object> FillDefaultBlueprintData()
        {
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add(VehicleEnergyForVehicleSettings.VehicleEnergyOn, HamsterWheelMotor.DefaultVehicleEnergyOn);
            dictionary.Add(VehicleEnergyForVehicleSettings.VehicleEnergyStorage, HamsterWheelMotor.DefaultVehicleEnergyStorage);
            dictionary.Add(VehicleEnergyForVehicleSettings.VehicleEnergyConsumption, HamsterWheelMotor.DefaultVehicleEnergyConsumption);
            return dictionary;
        }

        public override void BlueprintDataRetrieved()
        {
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyOn))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyOn, HamsterWheelMotor.DefaultVehicleEnergyOn);
            }
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyStorage))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyStorage, HamsterWheelMotor.DefaultVehicleEnergyStorage);
            }
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyConsumption))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyConsumption, HamsterWheelMotor.DefaultVehicleEnergyConsumption);
            }
        }

        public override VehicleEnergyForVehicleSettingsConfig GetVehicleEnergySettingsConfig()
        {
            return VehicleEnergyForVehicleSettingsConfig;
        }

        public void OnSettingChanged(string key, object value)
        {
            if (string.IsNullOrEmpty(key))
            {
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
            MVGameControllerBase.OperationRequests.UpdateWorldObjectDataPartial(vehicleWoID, key, value);
        }
    }
}
