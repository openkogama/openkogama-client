using System;
using UnityEngine;

public class HamsterWheelVisualization : VehicleVisualizationBase
{
    public GameObject wheel;
    [SerializeField]
    private VehicleBlinker vehicleBlinker;
    [SerializeField]
    private Transform hamsterWheelVisualizationRoot;
    public AvatarBlobShadowController blobShadow;
    public AudioSource audioSourceRolling;
    public AudioSource audioSourceWind;
    private VehicleSeatManager vehicleSeatManager;
    private float curHealth;
    private Vector3 prevPosition;
    private Vector3 velocity;
    private SpeedState speedState;
    private bool vehicleIsUnoccupied;
    private float unoccupiedTime;
    private float vehicleAboutToBeRemovedTime;

    public enum SpeedState
    {
        Idle = 0,
        Moving = 1
    }

    public HamsterWheelVisualization() { }

    private void Awake() { }
    public void Init(VehicleSeatManager vehicleSeatManager, float fullHealth, MVRuntimeDataVariableClampedFloat health, MVRuntimeDataVariable isMovingForward, MVRuntimeDataVariable isMovingBackwards, MVRuntimeDataVariable isGrounded, bool isInSpawner) { }
    public void OnSeatOccupiedChange() { }
    private void Update() { }
    private void FixedUpdate() { }
    private void OnEnable() { }
    private void OnDisable() { }
    private void OnHealthChange(float newHealth) { }
    private void OnGroundedChange(bool val) { }
    private void HandleUnoccupiedVehicle() { }
}
