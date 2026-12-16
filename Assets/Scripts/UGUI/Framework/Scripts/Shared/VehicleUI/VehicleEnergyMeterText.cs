using System;
using UnityEngine;
using UnityEngine.UI;
using WorldObjectTypes.VehicleEnergy;

namespace UGUI.Framework.Scripts.Shared.VehicleUI
{
    public class VehicleEnergyMeterText : VehicleMeterBase
    {
        private const int BlinkingLimit = 19;
        private const int BlinkHeight = 4;
        private static readonly Color WarningColor = Color.red;
        [SerializeField]
        private UnityEngine.UI.Text energyText;
        private bool isVisible;
        private VehicleEnergyContainer vehicleEnergyContainer;
        private int currentEnergyStatus = 100;
        private int lastBlink = -4;
        private Color originalColor;
        private Vector3 originalTextPos;

        public bool IsVisible => isVisible;

        public VehicleEnergyMeterText() { }
        static VehicleEnergyMeterText() { }

        private void Awake() { }
        public override void Initialize(bool insideVehicle, MVRigidBody rigidBody) { }
        public void UpdateEnergy() { }
        private void OnRefillCallback() { }
        private void VisualStuff() { }
    }
}
