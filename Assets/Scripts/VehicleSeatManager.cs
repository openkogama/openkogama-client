using System;
using System.Collections.Generic;
using UnityEngine;

public class VehicleSeatManager : MonoBehaviour
{
    public OnSeatOccupiedChangeDelegate OnSeatOccupiedChange;
    public List<VehicleSeatBase> seats;
    public TriggerBoxEvents triggerBoxEvents;
    private UseInteractor useInteractor;
    private MVVehicleBase woOwner;
    private int occupiedSeatCount;
    private bool isDead;
    private bool enterVehicleDisabled;

    public int OccupiedSeatsCount { get => default; }
    public VehicleSeatBase DriverSeat { get => default; }
    public bool EnterVehicleDisabled { get => default; set { } }

    public delegate void OnSeatOccupiedChangeDelegate();

    public VehicleSeatManager() { }

    private void OnIsDeadChange(object isDeadRuntime) { }
    public void Init(MVVehicleBase wo, MVRuntimeDataVariable isDeadRuntimeVariable) { }
    private bool CheckCanUse(int woId, MVInteractableBase avatarInteractable) { return default; }
    public bool Use(int userWoId) { return default; }
    public void AttachWorldObjectToSeat(int instigatorActorNr, bool instigatorIsLocal, MVAvatar vehicleUser, int vehicleSeatID) { }
    private void SetToSeatTransform(MVAvatar vehicleUser, int seatID) { }
    private void UpdateTriggerBoxEventsCollider() { }
    public void DetachFromSeat(MVAvatar vehicleUser) { }
}
