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
        static JetpackSettings() { }

        public override void Initialize(GameObject root) { }
        public override Dictionary<object, object> FillDefaultBlueprintData() { return default; }
        public override void BlueprintDataRetrieved() { }

        public override VehicleEnergyForVehicleSettingsConfig GetVehicleEnergySettingsConfig()
        {
            return VehicleEnergyForVehicleSettingsConfig;
        }

        public void OnSettingChanged(string key, object value) { }
    }
}
