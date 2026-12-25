using System;
using UnityEngine;

namespace WorldObjectTypes.VehiclesBase.Shared
{
    public class VehicleBaseObject : ObjectPrefab
    {
        [SerializeField]
        private AudioSource vehicleEnergyPickupSound;
        [SerializeField]
        protected BulletImpactVisualizer bulletImpactVisualizer;

        public IBulletImpactVisualizer BulletImpactVisualizer => bulletImpactVisualizer;
        public AudioSource VehicleEnergyPickupSound => vehicleEnergyPickupSound;

        public VehicleBaseObject() { }
    }
}
