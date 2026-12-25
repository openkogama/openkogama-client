using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace UGUI.Desktop.Scripts.EditMode.SettingsBoxes.Vehicles
{
    public abstract class VehicleBaseSettings : MonoBehaviour
    {
        [SerializeField]
        protected SettingsBase settingsBase;
        [SerializeField]
        private RectTransform canvas;
        [FormerlySerializedAs("vehicleEnergySettings")]
        [SerializeField]
        protected VehicleEnergyForVehicleSettings vehicleEnergyForVehicleSettings;
        public Action OnInitialized;
        protected MVWorldObjectSpawnerVehicle spawnerVehicle;
        protected MVVehicleBase vehicleBase;
        protected int vehicleWoID;
        protected Dictionary<object, object> bluePrintData;

        protected virtual Vector2 DefaultCanvasSize => new Vector2(800f, 700f);

        protected VehicleBaseSettings() { }

        public static string SettingsKey(string key)
        {
            return "BlueprintData\\" + key;
        }

        public object GetBluePrintData(object key)
        {
            return bluePrintData[key];
        }

        public void Initialize(int woID, GameObject root)
        {
            spawnerVehicle = (MVWorldObjectSpawnerVehicle)MVGameControllerBase.WOCM.GetWorldObjectClient(woID);
            vehicleWoID = spawnerVehicle.SpawnWorldObjectID;
            vehicleBase = (MVVehicleBase)MVGameControllerBase.WOCM.GetWorldObjectClient(vehicleWoID);
            settingsBase.Initialize(spawnerVehicle.SpawnWorldObjectID, root, vehicleBase.DocumentationType);
            bluePrintData = null;
            if (spawnerVehicle.SpawnWorldObjectID != -1)
            {
                if (vehicleBase.Data.TryGetValue("BlueprintData", out object value) && value is Dictionary<object, object> dictionary)
                {
                    bluePrintData = dictionary;
                }
                if (bluePrintData == null)
                {
                    bluePrintData = new Dictionary<object, object>();
                }
                BlueprintDataRetrieved();
            }
            else
            {
                bluePrintData = FillDefaultBlueprintData();
            }
            Initialize(root);
            OnInitialized?.Invoke();
        }

        public abstract void Initialize(GameObject root);
        public abstract Dictionary<object, object> FillDefaultBlueprintData();
        public abstract void BlueprintDataRetrieved();
        public abstract VehicleEnergyForVehicleSettingsConfig GetVehicleEnergySettingsConfig();

        public void OnVehicleEnergySettingsOpen()
        {
            vehicleEnergyForVehicleSettings.gameObject.SetActive(true);
            SetCanvasSize(VehicleEnergyForVehicleSettings.VehicleEnergyEditingCanvasSize);
        }

        public void SetCanvasSize(Vector2 size)
        {
            canvas.sizeDelta = size;
        }

        public void ResetCanvasSize()
        {
            canvas.sizeDelta = DefaultCanvasSize;
        }
    }
}
