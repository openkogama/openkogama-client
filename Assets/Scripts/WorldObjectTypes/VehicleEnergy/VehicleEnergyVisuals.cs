using System;
using UnityEngine;

namespace WorldObjectTypes.VehicleEnergy
{
    public class VehicleEnergyVisuals : MonoBehaviour
    {
        [SerializeField]
        private Transform vehicleEnergyRoot;
        [SerializeField]
        private MVVehicleEnergyObject vehicleEnergyObject;
        [SerializeField]
        private bool particleSystemOn;
        [SerializeField]
        private ParticleSystem particles;
        private RotateLocal rotateLocal;

        public VehicleEnergyVisuals() { }

        private void Awake()
        {
            if (particleSystemOn)
            {
                particles.Play(true);
            }
            else
            {
                particles.Stop(true);
            }
            rotateLocal = vehicleEnergyObject.gameObject.AddComponent<RotateLocal>();
            rotateLocal.rotationSpeed = 68f;
        }

        public void ToggleVisuals(bool val)
        {
            if (particleSystemOn)
            {
                particles.gameObject.SetActive(val);
            }
        }

        public void Rotate(bool onOff)
        {
            rotateLocal.enabled = onOff;
        }
    }
}
