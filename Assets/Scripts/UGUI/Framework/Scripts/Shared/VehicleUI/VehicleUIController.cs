using System;
using UnityEngine;

namespace UGUI.Framework.Scripts.Shared.VehicleUI
{
    public class VehicleUIController : MonoBehaviour
    {
        [SerializeField]
        private RectTransform rectTransform;
        [SerializeField]
        private SpeedOMeter speedOMeter;
        [SerializeField]
        private VehicleEnergyMeterText vehicleEnergyMeter;
        private bool insideVehicle;
        private MVRigidBody rigidBody;
        private bool hasRigidBody;

        public VehicleUIController() { }

        private void Awake() { }

        private void OnSpawnRoleModeChange(int i)
        {
            UpdateRigidBody();
            UpdateUI();
        }

        private void Start()
        {
            UpdateRigidBody();
            UpdateUI();
        }

        private void UpdateRigidBody() { }
        private void OnIsInVehicleChange(bool value) { }
        private void OnSpeedOMeterShowHide(bool visible, float alpha) { }
        private void UpdateUI() { }
        private void UpdateVisibility() { }
        private void FixedUpdate() { }
    }
}
