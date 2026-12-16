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

        private void Awake()
        {
            rectTransform.gameObject.SetActive(false);
            MVGameControllerBase.SpawnRoleDataMediatorLocal.IsInVehicle.OnChange += OnIsInVehicleChange;
            MVGameControllerBase.LocalPlayer.SpawnRolesManager.OnSpawnRoleActivated += OnSpawnRoleModeChange;
            SpeedOMeter obj = speedOMeter;
            obj.OnShowHide = (Action<bool, float>)Delegate.Combine(obj.OnShowHide, new Action<bool, float>(OnSpeedOMeterShowHide));
        }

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

        private void UpdateRigidBody()
        {
            if (MVGameControllerBase.WOCM != null && MVGameControllerBase.Game.PlayerController.CurrentWorldObject != null)
            {
                rigidBody = MVGameControllerBase.Game.PlayerController.CurrentWorldObject.GameObject.GetComponent<MVRigidBody>();
                hasRigidBody = rigidBody != null;
                if (!hasRigidBody)
                {
                    insideVehicle = false;
                }
            }
            else
            {
                insideVehicle = false;
                rigidBody = null;
                hasRigidBody = false;
            }
        }

        private void OnIsInVehicleChange(bool value)
        {
            insideVehicle = value;
            UpdateRigidBody();
            UpdateUI();
        }

        private void OnSpeedOMeterShowHide(bool visible, float alpha)
        {
            if (visible || !vehicleEnergyMeter.IsVisible)
            {
                UpdateVisibility();
                rectTransform.gameObject.SetActive(visible);
            }
        }

        private void UpdateUI()
        {
            speedOMeter.Initialize(insideVehicle, rigidBody);
            vehicleEnergyMeter.Initialize(insideVehicle, rigidBody);
            UpdateVisibility();
        }

        private void UpdateVisibility()
        {
            rectTransform.gameObject.SetActive(insideVehicle || speedOMeter.IsVisible);
        }

        private void FixedUpdate()
        {
            if (hasRigidBody)
            {
                speedOMeter.UpdateSpeed();
                vehicleEnergyMeter.UpdateEnergy();
            }
        }
    }
}
