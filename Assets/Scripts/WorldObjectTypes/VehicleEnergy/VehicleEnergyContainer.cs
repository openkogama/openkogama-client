using System;
using System.Collections.Generic;
using System.Linq;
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

        public void RefillEnergy(VehicleEnergyRefill vehicleEnergyRefill)
        {
            VehicleEnergyRefillPrediction existing;
            if (vehicleEnergyRefill.prediction)
            {
                if (!predictions.ContainsKey(vehicleEnergyRefill.spawnerId))
                {
                    DoPrediction(vehicleEnergyRefill);
                    DoRefillEnergy(vehicleEnergyRefill);
                }
            }
            else if (predictions.TryGetValue(vehicleEnergyRefill.spawnerId, out existing))
            {
                if (existing.vehicleEnergyRefill.spawnerId == vehicleEnergyRefill.spawnerId && Mathf.Abs(existing.vehicleEnergyRefill.amount - vehicleEnergyRefill.amount) < 0.01f)
                {
                    ConfirmPrediction(vehicleEnergyRefill);
                }
                else
                {
                    RollbackPrediction(existing.vehicleEnergyRefill);
                }
            }
        }

        private void ConfirmPrediction(VehicleEnergyRefill vehicleEnergyRefill)
        {
            predictions.Remove(vehicleEnergyRefill.spawnerId);
        }

        private void FixedUpdate()
        {
            counter++;
            if (counter <= 50)
            {
                return;
            }
            counter = 0;
            foreach (KeyValuePair<int, VehicleEnergyRefillPrediction> prediction in predictions.ToList())
            {
                if (Time.time - prediction.Value.timestamp > 5f)
                {
                    DoRollback(prediction.Key, prediction.Value.vehicleEnergyRefill);
                }
            }
        }

        public void RollbackPrediction(int spawnerId)
        {
            if (predictions.TryGetValue(spawnerId, out VehicleEnergyRefillPrediction existing))
            {
                DoRollback(spawnerId, existing.vehicleEnergyRefill);
            }
        }

        private void DoRollback(int key, VehicleEnergyRefill vehicleEnergyRefill)
        {
            RollbackPrediction(vehicleEnergyRefill);
            predictions.Remove(key);
        }

        private void RollbackPrediction(VehicleEnergyRefill existingRefill)
        {
            energyStorage -= existingRefill.amount * originalEnergyStorage;
            if (energyStorage < 0f)
            {
                energyStorage = 0f;
            }
        }

        private void DoPrediction(VehicleEnergyRefill vehicleEnergyRefill)
        {
            predictions.Add(vehicleEnergyRefill.spawnerId, new VehicleEnergyRefillPrediction
            {
                vehicleEnergyRefill = vehicleEnergyRefill,
                timestamp = Time.time
            });
        }

        private void DoRefillEnergy(VehicleEnergyRefill vehicleEnergyRefill)
        {
            energyStorage += vehicleEnergyRefill.amount * originalEnergyStorage;
            if (energyStorage > originalEnergyStorage)
            {
                energyStorage = originalEnergyStorage;
            }
            OnRefill?.Invoke();
        }
    }
}
