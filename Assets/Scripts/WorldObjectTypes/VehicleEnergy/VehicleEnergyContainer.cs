using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldObjectTypes.VehicleEnergy
{
    public class VehicleEnergyContainer : MonoBehaviour
    {
        private bool consumingEnergy;
        private float originalEnergyStorage;
        private float energyStorage;
        private float consumption;
        private readonly Dictionary<int, VehicleEnergyRefillPrediction> predictions = new Dictionary<int, VehicleEnergyRefillPrediction>();
        private int counter;
        public Action OnRefill;

        public bool UsingEnergy { get; private set; }
        public bool IsConsumingEnergy => UsingEnergy && consumingEnergy;
        public bool OutOfEnergy => UsingEnergy && energyStorage <= 0f;
        public float EnergyStatus => energyStorage / originalEnergyStorage;

        public VehicleEnergyContainer() { }

        public void Consume()
        {
            if (UsingEnergy && consumingEnergy && energyStorage > 0f)
            {
                energyStorage -= consumption;
                if (energyStorage < 0f)
                {
                    energyStorage = 0f;
                }
            }
        }

        public void Init(VehicleEnergyContainerConfig config)
        {
            UsingEnergy = config.usingEnergy;
            originalEnergyStorage = (float)config.storage * 100f;
            energyStorage = originalEnergyStorage;
            consumption = config.consumption;
        }

        public void ConsumesEnergy(bool consuming)
        {
            consumingEnergy = consuming;
        }

        public void RefillEnergy(VehicleEnergyRefill vehicleEnergyRefill) { }
        private void ConfirmPrediction(VehicleEnergyRefill vehicleEnergyRefill) { }
        private void FixedUpdate() { }
        public void RollbackPrediction(int spawnerId) { }
        private void DoRollback(int key, VehicleEnergyRefill vehicleEnergyRefill) { }
        private void RollbackPrediction(VehicleEnergyRefill existingRefill) { }
        private void DoPrediction(VehicleEnergyRefill vehicleEnergyRefill) { }
        private void DoRefillEnergy(VehicleEnergyRefill vehicleEnergyRefill) { }
    }
}
