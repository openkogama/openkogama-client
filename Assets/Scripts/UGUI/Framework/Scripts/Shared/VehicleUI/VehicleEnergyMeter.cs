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

        private void Awake()
        {
            originalColor = progressBarImage.color;
        }

        public override void Initialize(bool insideVehicle, MVRigidBody rigidBody)
        {
            vehicleEnergyContainer = null;
            if (rigidBody != null)
            {
                vehicleEnergyContainer = rigidBody.GetComponent<VehicleEnergyContainer>();
            }
            if (vehicleEnergyContainer != null)
            {
                updateEnergy = vehicleEnergyContainer.UsingEnergy;
                vehicleEnergyContainer.OnRefill += OnRefillCallback;
            }
            else
            {
                updateEnergy = false;
            }
            if (!insideVehicle && currentColor.HasValue)
            {
                StopBlinkingBar();
            }
            UpdateEnergy();
        }

        public void UpdateEnergy()
        {
            if (updateEnergy)
            {
                progressBar.Progress = vehicleEnergyContainer.EnergyStatus;
                VisualStuff();
            }
        }

        private void OnRefillCallback()
        {
            if (!updateEnergy)
            {
                return;
            }
            if (currentColor == WarningColor)
            {
                StopBlinkingBar();
            }
            else if (currentColor == RefillColor)
            {
                StopCoroutine(StopBlinking());
                StartCoroutine(StopBlinking());
                return;
            }
            currentColor = RefillColor;
            StartCoroutine(BlinkingBar());
            StartCoroutine(StopBlinking());
        }

        private IEnumerator StopBlinking()
        {
            yield return new WaitForSeconds(3f);
            currentColor = null;
        }

        private void VisualStuff()
        {
            if (progressBar.Progress <= BlinkingLimit && progressBar.Progress > 0f)
            {
                if (!currentColor.HasValue)
                {
                    currentColor = WarningColor;
                    StartCoroutine(BlinkingBar());
                }
            }
            else if (currentColor.HasValue && currentColor == WarningColor)
            {
                StopBlinkingBar();
            }
        }

        private void StopBlinkingBar()
        {
            StopCoroutine(BlinkingBar());
            progressBarImage.color = originalColor;
            currentColor = null;
        }

        private IEnumerator BlinkingBar()
        {
            while (updateEnergy && currentColor.HasValue)
            {
                progressBarImage.color = currentColor.Value;
                yield return new WaitForSeconds(BlinkingTime);
                progressBarImage.color = originalColor;
                yield return new WaitForSeconds(BlinkingTime);
            }
        }
    }
}
