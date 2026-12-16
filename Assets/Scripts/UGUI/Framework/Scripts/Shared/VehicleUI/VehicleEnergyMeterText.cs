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

        private void Awake()
        {
            originalColor = energyText.color;
        }

        public override void Initialize(bool insideVehicle, MVRigidBody rigidBody)
        {
            vehicleEnergyContainer = null;
            originalTextPos = energyText.transform.localPosition;
            currentEnergyStatus = 100;
            if (rigidBody != null)
            {
                vehicleEnergyContainer = rigidBody.GetComponent<VehicleEnergyContainer>();
            }
            if (vehicleEnergyContainer != null)
            {
                isVisible = vehicleEnergyContainer.UsingEnergy;
                VehicleEnergyContainer obj = vehicleEnergyContainer;
                obj.OnRefill = (Action)Delegate.Combine(obj.OnRefill, new Action(OnRefillCallback));
            }
            else
            {
                isVisible = false;
            }
            base.RectTransform.gameObject.SetActive(isVisible);
            UpdateEnergy();
        }

        public void UpdateEnergy()
        {
            if (isVisible)
            {
                int num = (int)(vehicleEnergyContainer.EnergyStatus * 100f);
                if (num < currentEnergyStatus)
                {
                    currentEnergyStatus = num;
                }
                else if (num > currentEnergyStatus)
                {
                    currentEnergyStatus++;
                }
                energyText.text = currentEnergyStatus.ToString();
                VisualStuff();
            }
        }

        private void OnRefillCallback()
        {
        }

        private void VisualStuff()
        {
            if (currentEnergyStatus <= BlinkingLimit)
            {
                energyText.color = WarningColor;
                if (lastBlink >= BlinkHeight)
                {
                    lastBlink = -BlinkHeight;
                }
                Vector3 localPosition = energyText.transform.localPosition;
                float y = ((lastBlink < 0) ? (localPosition.y + 1f) : (localPosition.y - 1f));
                energyText.transform.localPosition = new Vector3(originalTextPos.x, y, originalTextPos.z);
                lastBlink++;
            }
            else
            {
                energyText.color = originalColor;
                energyText.transform.localPosition = originalTextPos;
            }
        }
    }
}
