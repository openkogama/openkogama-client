using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WorldObjectTypes.VehicleEnergy;

namespace UGUI.Framework.Scripts.Shared.VehicleUI
{
    public class VehicleEnergyMeter : VehicleMeterBase
    {
        [SerializeField]
        private ProgressBar progressBar;
        [SerializeField]
        private Image progressBarImage;
        private bool updateEnergy;
        private VehicleEnergyContainer vehicleEnergyContainer;
        private const float BlinkingLimit = 0.15f;
        private const float BlinkingTime = 0.3f;
        private Color originalColor;
        private Color? currentColor;
        private static readonly Color WarningColor = Color.red;
        private static readonly Color RefillColor = Color.white;

        public VehicleEnergyMeter() { }
        static VehicleEnergyMeter() { }

        private void Awake() { }
        public override void Initialize(bool insideVehicle, MVRigidBody rigidBody) { }
        public void UpdateEnergy() { }
        private void OnRefillCallback() { }
        private IEnumerator StopBlinking() { return default; }
        private void VisualStuff() { }
        private void StopBlinkingBar() { }
        private IEnumerator BlinkingBar() { return default; }
    }
}
