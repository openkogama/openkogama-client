using System;
using UnityEngine;

namespace WorldObjectTypes.VehicleEnergy
{
    public class MVVehicleEnergyObject : ObjectPrefab
    {
        [SerializeField]
        private VehicleEnergyVisuals vehicleEnergyVisuals;

        public VehicleEnergyVisuals VehicleEnergyVisuals => vehicleEnergyVisuals;
        public GameObject VehicleEnergyVisualsGameObject => vehicleEnergyVisuals.gameObject;

        public MVVehicleEnergyObject() { }

        public void Taken()
        {
            vehicleEnergyVisuals.ToggleVisuals(false);
        }

        public void Spawned()
        {
            vehicleEnergyVisuals.ToggleVisuals(true);
        }
    }
}
