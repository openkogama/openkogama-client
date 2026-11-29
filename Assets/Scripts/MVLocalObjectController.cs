using System;
using System.Collections.Generic;
using MV.Common;

public class MVLocalObjectController : IUpdatecontrollerSubscriberUpdate, IUpdatecontrollerSubscriberFixedUpdate
{
    private const int MaxLocalControlledObjects = 4;
    private readonly IInputToPlayerMovement movementMap;
    private InputToInGameAction interactionInput;
    private IAttachInterface attachState;
    private readonly List<ILocalObject> localControlledStack;
    private readonly Dictionary<int, DismountedPlayerControlledObject> dismountedLocalControlledObjects;
    private readonly MVWorldObjectClientManagerNetwork worldObjectClientManagerNetwork;
    public const float TimeBeforeUnregister = 30f;

    public bool IsEnteringVehicle { get => default; }
    public HashSet<int> LocalControlledWorldObjects { get => default; }
    public MVWorldObjectClient CurrentWorldObject { get => default; }

    private class AvatarLocalObjectPlaceHolder : ILocalObject
    {
        public int Id { get; private set; }

        public AvatarLocalObjectPlaceHolder() { }

        public InputToInGameAction Update(InputToInGameAction movementMap) { return default; }
        public IInputToPlayerMovement FixedUpdate(IInputToPlayerMovement movementMap) { return default; }
    }

    internal interface IAttachInterface
    {
    }

    internal class DetachState : IAttachInterface
    {
        public DetachState() { }
    }

    internal class AttachState : IAttachInterface
    {
        private bool transformDataWasSuspended;
        private int woID;

        public AttachState(int worldObjectID) { }

        public void HandleAttachFailed() { }
        public override string ToString() { return default; }
    }

    internal class DismountedPlayerControlledObject
    {
        private float dismountTime;
        private ILocalObject playerControlledObject;

        public ILocalObject PlayerControlledObject { get => default; }

        public DismountedPlayerControlledObject(ILocalObject playerControlledObject) { }

        public bool ReadyToUnRegister() { return default; }
        public void SetTimeBeforeUnregister(float newTimeBeforeUnregister) { }
    }

    public MVLocalObjectController(MVWorldObjectClientManagerNetwork worldObjectClientManagerNetwork) { }

    private static IInputToPlayerMovement CreateInputToPlayerMovement(MVGameMode gameMode) { return default; }
    public void SetAvatarLocalObject(ILocalObject localObject) { }
    public void RemoveAvatarLocalObject() { }
    public void Push(ILocalObject localObject) { }
    public void UpdateControllerUpdate() { }
    public void UpdateControllerFixedUpdate() { }
    public bool DetachWorldObjectFromVehicle(int worldObjectID, ref int vehicleID, bool leaveBecauseOfServer) { return default; }
    public void OverrideRemoveTimeForDismountedWorldObject(int woID, float timeBeforeUnregister) { }
    public void OnAttachWorldObjectToSeat(int instigatorActorNr, int seatOwnerWoID, int worldObjectID, int seatID) { }
    public bool AttachWorldObjectToSeat(int seatOwnerWoID, int worldObjectID, VehicleSeatBase seatBase) { return default; }
    public bool SpawnVehicleWithDriver(int worldObjectSpawnerVehicleID, int worldObjectID, VehicleSeatBase seatBase) { return default; }
    public bool VehicleEnergyUseRequest(int worldObjectSpawnerVehicleEnergyID, int worldObjectID) { return default; }
    public bool IsInsideVehicle(MVWorldObjectClient worldObjectClient = null) { return default; }
    public bool IsInsideVehicleUsingEnergy(MVWorldObjectClient worldObjectClient = null) { return default; }
    public void VehicleEnergyUseResponse(bool success, Dictionary<byte, object> returnValues) { }
    public void HandleDetachWorldObjectFromVehicle(bool success) { }
    public void HandleAttachWorldObjectToSeat(bool success) { }
    private void UpdateLocalControlledObjects() { }
    private void UpdateDismountedPlayerControlledObjects() { }
    private void FixedUpdateLocalControlledObjects() { }
    private void FixedUpdateDismountedPlayerControlledObjects() { }
    private bool HandleAttachFailed() { return default; }
}
