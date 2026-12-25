using System.Globalization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WorldObjectTypes.VehicleEnergy;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Vehicles
{
    public class VehicleEnergySettings : MonoBehaviour, IHandleSettingChanged
    {
        [SerializeField]
        private SettingsBase settingsBase;
        [SerializeField]
        private SettingsInputField nameInputField;
        [SerializeField]
        private SettingsSlider spawnOptionsSlider;
        [SerializeField]
        private SettingsInputFieldSlider spawnOptionsInputSlider;
        [SerializeField]
        private SettingsSlider spawnTimeSlider;
        [SerializeField]
        private SettingsInputFieldSlider spawnTimeInputSlider;
        [SerializeField]
        private SettingsSlider energyAmountSlider;
        [SerializeField]
        private SettingsInputFieldSlider energyAmountInputSlider;
        private Dictionary<object, object> vehicleEnergyBpData;
        private Dictionary<object, object> spawnerBpData;
        private int vehicleEnergyWoID;
        private MVWorldObjectSpawnerVehicleEnergy vehicleEnergySpawner;
        private MVVehicleEnergy vehicleEnergySpawnObject;

        public static class DataKeys
        {
            public const string Name = "VehicleEnergyName";
            public const string SpawnOption = "RespawnCount";
            public const string SpawnTime = "RespawnInterval";
            public const string EnergyAmount = "VehicleEnergyAmount";
        }

        public VehicleEnergySettings() { }

        public void Initialize(int woID, GameObject root)
        {
            vehicleEnergySpawner = (MVWorldObjectSpawnerVehicleEnergy)MVGameControllerBase.WOCM.GetWorldObjectClient(woID);
            vehicleEnergyWoID = vehicleEnergySpawner.SpawnWorldObjectID;
            vehicleEnergySpawnObject = (MVVehicleEnergy)MVGameControllerBase.WOCM.GetWorldObjectClient(vehicleEnergyWoID);
            settingsBase.Initialize(vehicleEnergyWoID, root, MVWorldObjectDocumentationType.VehicleEnergy);
            InitVehicleEnergyBpData();
            InitSpawnerBpData();
            nameInputField.Initialize(VehicleBaseSettings.SettingsKey(DataKeys.Name), (string)vehicleEnergyBpData[DataKeys.Name]);
            int num = (int)spawnerBpData[DataKeys.SpawnOption];
            if (num == -1)
            {
                num = 10;
            }
            spawnOptionsSlider.Initialize(VehicleBaseSettings.SettingsKey(DataKeys.SpawnOption), num, 1, 10);
            spawnOptionsInputSlider.Initialize(VehicleBaseSettings.SettingsKey(DataKeys.SpawnOption), num);
            UpdateSpawnOptionText(num);
            float value = Convert.ToSingle(spawnerBpData[DataKeys.SpawnTime], CultureInfo.InvariantCulture) / 1000f;
            spawnTimeSlider.Initialize(VehicleBaseSettings.SettingsKey(DataKeys.SpawnTime), value, 5f, 240f);
            spawnTimeInputSlider.Initialize(VehicleBaseSettings.SettingsKey(DataKeys.SpawnTime), value);
            energyAmountSlider.Initialize(VehicleBaseSettings.SettingsKey(DataKeys.EnergyAmount), (int)vehicleEnergyBpData[DataKeys.EnergyAmount], 5, 100);
            energyAmountInputSlider.Initialize(VehicleBaseSettings.SettingsKey(DataKeys.EnergyAmount), (int)vehicleEnergyBpData[DataKeys.EnergyAmount]);
        }

        private void InitVehicleEnergyBpData()
        {
            vehicleEnergyBpData = null;
            if (vehicleEnergyWoID == -1)
            {
                vehicleEnergyBpData = new Dictionary<object, object>
                {
                    { DataKeys.Name, "Vehicle Energy" },
                    { DataKeys.EnergyAmount, 30 }
                };
                return;
            }
            if (vehicleEnergySpawnObject.Data.TryGetValue(MVBlueprintBase.BlueprintDataKey, out object value))
            {
                vehicleEnergyBpData = value as Dictionary<object, object>;
            }
            if (vehicleEnergyBpData == null)
            {
                vehicleEnergyBpData = new Dictionary<object, object>();
            }
            if (!vehicleEnergyBpData.ContainsKey(DataKeys.Name))
            {
                vehicleEnergyBpData.Add(DataKeys.Name, "Vehicle Energy");
            }
            if (!vehicleEnergyBpData.ContainsKey(DataKeys.EnergyAmount))
            {
                vehicleEnergyBpData.Add(DataKeys.EnergyAmount, 30);
            }
        }

        private void InitSpawnerBpData()
        {
            spawnerBpData = null;
            if (vehicleEnergyWoID == -1)
            {
                spawnerBpData = new Dictionary<object, object>
                {
                    { DataKeys.SpawnOption, 10 },
                    { DataKeys.SpawnTime, 15000 }
                };
                return;
            }
            if (vehicleEnergySpawner.Data.TryGetValue(MVBlueprintBase.BlueprintDataKey, out object value))
            {
                spawnerBpData = value as Dictionary<object, object>;
            }
            if (spawnerBpData == null)
            {
                spawnerBpData = new Dictionary<object, object>();
            }
            if (!spawnerBpData.ContainsKey(DataKeys.SpawnOption))
            {
                spawnerBpData.Add(DataKeys.SpawnOption, 10);
            }
            if (!spawnerBpData.ContainsKey(DataKeys.SpawnTime))
            {
                spawnerBpData.Add(DataKeys.SpawnTime, 15000);
            }
        }

        public void OnSettingChanged(string key, object value)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }
            int worldObjectID = vehicleEnergyWoID;
            if (key != VehicleBaseSettings.SettingsKey(DataKeys.Name))
            {
                if (key == VehicleBaseSettings.SettingsKey(DataKeys.SpawnTime))
                {
                    worldObjectID = vehicleEnergySpawner.Id;
                    value = Convert.ToInt32(value) * 1000;
                }
                else if (key == VehicleBaseSettings.SettingsKey(DataKeys.SpawnOption))
                {
                    worldObjectID = vehicleEnergySpawner.Id;
                    int num = Convert.ToInt32(value);
                    value = ((num == 10) ? -1 : num);
                    UpdateSpawnOptionText(num);
                }
                else if (key == VehicleBaseSettings.SettingsKey(DataKeys.EnergyAmount))
                {
                    value = Convert.ToInt32(value);
                }
                else
                {
                    settingsBase.OnSettingChanged(key, value);
                }
            }
            MVGameControllerBase.OperationRequests.UpdateWorldObjectDataPartial(worldObjectID, key, value);
            vehicleEnergySpawner.OnDataUpdate();
            vehicleEnergySpawnObject.OnDataUpdate();
        }

        private void UpdateSpawnOptionText(int newSpawnOption)
        {
            if (newSpawnOption == 10)
            {
                spawnOptionsInputSlider.InputField.contentType = InputField.ContentType.Standard;
                spawnOptionsInputSlider.InputField.text = "∞";
            }
        }
    }
}
