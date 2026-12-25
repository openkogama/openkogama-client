using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Vehicles
{
    public class JetpackSettings : VehicleBaseSettings, IHandleSettingChanged
    {
        public static readonly VehicleEnergyForVehicleSettingsConfig VehicleEnergyForVehicleSettingsConfig = new VehicleEnergyForVehicleSettingsConfig
        {
            storageMinValue = 4,
            storageMaxValue = 45,
            consumptionMinValue = 1,
            consumptionMaxValue = 8
        };

        protected override Vector2 DefaultCanvasSize => new Vector2(689.5f, 600f);

        public JetpackSettings() { }

        public override void Initialize(GameObject root) { }

        public override Dictionary<object, object> FillDefaultBlueprintData()
        {
            return new Dictionary<object, object>
            {
                { VehicleEnergyForVehicleSettings.VehicleEnergyOn, JetPackMotor.DefaultVehicleEnergyOn },
                { VehicleEnergyForVehicleSettings.VehicleEnergyStorage, JetPackMotor.DefaultVehicleEnergyStorage },
                { VehicleEnergyForVehicleSettings.VehicleEnergyConsumption, JetPackMotor.DefaultVehicleEnergyConsumption }
            };
        }

        public override void BlueprintDataRetrieved()
        {
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyOn))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyOn, JetPackMotor.DefaultVehicleEnergyOn);
            }
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyStorage))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyStorage, JetPackMotor.DefaultVehicleEnergyStorage);
            }
            if (!bluePrintData.ContainsKey(VehicleEnergyForVehicleSettings.VehicleEnergyConsumption))
            {
                bluePrintData.Add(VehicleEnergyForVehicleSettings.VehicleEnergyConsumption, JetPackMotor.DefaultVehicleEnergyConsumption);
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
