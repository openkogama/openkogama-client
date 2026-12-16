using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Vehicles
{
    public class HamsterWheelSettings : VehicleBaseSettings, IHandleSettingChanged
    {
        public static readonly VehicleEnergyForVehicleSettingsConfig VehicleEnergyForVehicleSettingsConfig;

        protected override Vector2 DefaultCanvasSize { get => default; }

        public HamsterWheelSettings() { }
        static HamsterWheelSettings() { }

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
