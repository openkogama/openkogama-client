using System;
using System.Collections;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

namespace WorldObjectTypes.VehicleEnergy
{
    public class MVVehicleEnergy : MVBlueprintBase
    {
        public const string DefaultName = "Vehicle Energy";
        public const int DefaultSpawnOption = 10;
        public const int MinSpawnOption = 1;
        public const int MaxSpawnOption = 10;
        public const int DefaultSpawnTime = 15;
        public const int MinSpawnTime = 5;
        public const int MaxSpawnTime = 240;
        public const int DefaultEnergyAmount = 30;
        public const int MinEnergyAmount = 5;
        public const int MaxEnergyAmount = 100;
        private EditableCubeModelWrapper editableCubeModelWrapper;
        private MVVehicleEnergyObject vehicleEnergyObject;

        public override MVWorldObjectDocumentationType DocumentationType => MVWorldObjectDocumentationType.VehicleEnergy;
        public MVCubeModelInstance CubeModelInstance => editableCubeModelWrapper.CubeModel;
        public GameObject VehicleEnergyVisualsGameObject { get; private set; }
        public VehicleEnergyConfiguration VehicleEnergyConfig { get; private set; }

        public struct VehicleEnergyConfiguration
        {
            public string name;
            public int spawnOption;
            public int spawnTime;
            public int energyAmount;
        }

        public MVVehicleEnergy(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects)
            : base(data, PrefabPool.Instance.VehicleEnergyPrefab, worldObjects)
        {
            interactionFlags |= InteractionFlags.CanEdit | InteractionFlags.HasSettings;
            vehicleEnergyObject = (MVVehicleEnergyObject)component;
            VehicleEnergyVisualsGameObject = vehicleEnergyObject.VehicleEnergyVisualsGameObject;
        }

        public override void Initialize()
        {
            base.Initialize();
            LayerUtil.SetLayerRecursively(transform, "Default", "Player");
            UpdateVehicleEnergyConfig();
            MVCubeModelInstance mVCubeModelInstance = GetChild("VehicleEnergyCubeModel") as MVCubeModelInstance;
            if (mVCubeModelInstance != null)
            {
                mVCubeModelInstance.Visible = true;
                editableCubeModelWrapper = new EditableCubeModelWrapper(mVCubeModelInstance, new IntVector(-5, -2, -5), new IntVector(2, 6, 3), 20);
            }
        }

        private void UpdateVehicleEnergyConfig()
        {
            VehicleEnergyConfig = ReadWorldObjectData();
        }

        public override void OnDataUpdate()
        {
            base.OnDataUpdate();
            UpdateVehicleEnergyConfig();
        }

        private VehicleEnergyConfiguration ReadWorldObjectData()
        {
            VehicleEnergyConfiguration result = CreateDefaultVehicleEnergyConfig();
            if (blueprintData.TryGetValue("VehicleEnergyName", out object value))
            {
                result.name = value as string;
            }
            if (blueprintData.TryGetValue("RespawnCount", out object value2))
            {
                result.spawnOption = (int)value2;
            }
            if (blueprintData.TryGetValue("RespawnInterval", out object value3))
            {
                result.spawnTime = (int)value3;
            }
            if (blueprintData.TryGetValue("VehicleEnergyAmount", out object value4))
            {
                result.energyAmount = (int)value4;
            }
            return result;
        }

        private static VehicleEnergyConfiguration CreateDefaultVehicleEnergyConfig()
        {
            VehicleEnergyConfiguration result = default(VehicleEnergyConfiguration);
            result.name = DefaultName;
            result.spawnOption = DefaultSpawnOption;
            result.spawnTime = DefaultSpawnTime;
            result.energyAmount = DefaultEnergyAmount;
            return result;
        }

        public void Taken()
        {
            ToggleColliders(val: false);
            vehicleEnergyObject.Taken();
        }

        public void Spawned()
        {
            ToggleColliders(val: true);
            vehicleEnergyObject.Spawned();
        }

        private void ToggleColliders(bool val)
        {
            if (editableCubeModelWrapper == null)
            {
                return;
            }
            foreach (KeyValuePair<IntVector, ChunkInstances.ChunkInstanceVariables> item in (IEnumerable)CubeModelInstance.ChunkInstances)
            {
                item.Value.collider.enabled = val;
            }
        }

        public override void Select(Color color)
        {
            AddSelectionBox();
        }

        public override void DeSelect()
        {
            RemoveSelectionBox();
        }

        public override bool OnEnterObject(EditorStateMachine e)
        {
            vehicleEnergyObject.VehicleEnergyVisuals.Rotate(false);
            return editableCubeModelWrapper.OnEnterObject(e);
        }

        public override bool OnExitObject(EditorStateMachine e)
        {
            vehicleEnergyObject.VehicleEnergyVisuals.Rotate(true);
            return editableCubeModelWrapper.OnExitObject(e);
        }
    }
}
