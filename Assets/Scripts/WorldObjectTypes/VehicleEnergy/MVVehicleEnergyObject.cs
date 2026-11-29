using System;
using UnityEngine;

namespace WorldObjectTypes.VehicleEnergy
{
    public class MVVehicleEnergyObject : ObjectPrefab
    {
        [SerializeField]
        private VehicleEnergyVisuals vehicleEnergyVisuals;

        public VehicleEnergyVisuals VehicleEnergyVisuals { get => default; }
        public GameObject VehicleEnergyVisualsGameObject { get => default; }

        public MVVehicleEnergyObject() { }

        public void Taken() { }
        public void Spawned() { }
    }
}
