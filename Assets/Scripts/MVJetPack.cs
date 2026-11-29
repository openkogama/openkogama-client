using System;
using System.Collections.Generic;
using UnityEngine;
using WorldObjectTypes.JetPack;
using WorldObjectTypes.VehicleEnergy;
using WorldObjectTypes.VehiclesBase.Shared;

public class MVJetPack : MVVehicleBase
{
    private CullingSubscriberDynamic cullingSubscriberDynamic;
    private EditableCubeModelWrapper editableCubeModelWrapper;
    private MVRuntimeDataVariableClampedFloat shield;
    public MVRuntimeDataVariableClampedFloat Health;
    public MVRuntimeDataVariable Modifiers;
    public MVRuntimeDataVariable JetMode;
    private JetPackParameters jetPackParameters;
    private JetPackType jetPackType;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public MVRuntimeDataVariableClampedFloat Shield { get => default; set { } }

    public enum JetModeType : byte
    {
        Off = 0,
        On = 1,
        Overheating = 2,
        NotSet = 3
    }

    public enum JetPackType : byte
    {
        JetPack = 0,
        JetPackDeluxe = 1
    }

    protected class LocalObjectsJetPack : MVVehicleBase.LocalObjectsBase
    {
        private float thrustTimeOverheatThreshold;
        private float thrustTimeWarning;
        private float thrustTime;
        private float coolDownFactor;
        private JetPackMotor vehicleMotor;
        private MVJetPack owner;
        private MVTriggerHandler triggerHandler;
        private MVPickupOwner avatarPickupOwner;
        private bool walkMode;
        private bool leaveMode;
        private SmoothCharacterController avatarController;
        private Camera mainCamera;
        private JetPackVisualization jetPackVisualization;
        private MVAvatarLocal vehicleUser;
        private bool wasFiring;
        private int framesGrounded;
        private int framesGroundedThreshold;

        public override int Id { get => default; }
        protected override MVVehicleBase Owner { get => default; }

        public LocalObjectsJetPack(MVJetPack vehicleBase, MVAvatarLocal vehicleUser, JetPackParameters jetPackTypeParameters, VehicleSeatBase seat) { }

        private void OnFiring(bool isFiring) { }
        public override void Destroy() { }
        public override void Leave() { }
        public override InputToInGameAction Update(InputToInGameAction interactionInput) { return default; }
        public override void Enter() { }
        public override IInputToPlayerMovement FixedUpdate(IInputToPlayerMovement movementMap) { return default; }
        public override void RefillEnergy(VehicleEnergyRefill vehicleEnergyRefill) { }
        public override bool UsesEnergy() { return default; }
        public override void RollbackVehicleRefillEnergyPrediction(int spawnerId) { }
        private bool WalkMode(bool thrust) { return default; }
        private bool EvaluateThrust(bool thrust) { return default; }
        private void OverheatUpdate(bool thrust) { }
        private Quaternion FiringDirectionRotation() { return default; }
        public IInputToPlayerMovement HandleWalkMode(IInputToPlayerMovement movementMap) { return default; }
    }

    public MVJetPack(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    protected override VehicleEnergyContainerConfig SetupVehicleEnergyContainerConfig() { return default; }
    public override void Initialize() { }
    public override void InitializeInventory() { }
    public override bool OnEnterObject(EditorStateMachine e) { return default; }
    public override bool OnExitObject(EditorStateMachine e) { return default; }
    public override void Destroy() { }
    public override bool CompareWithKoGaMaPackage(MVWorldObjectClient wo, KoGaMaPackageClient koGaMaPackageClient, ref int insertedByProfileId) { return default; }
    protected override void VehicleEntered(MVAvatar vehicleUser, int seatID) { }
    protected override LocalObjectsBase CreateLocalObjects(int seatID, MVAvatarLocal vehicleUser) { return default; }
    public override Bounds GetLocalBounds(BoundsContext boundsContext) { return default; }
    private void OnIsDeadChange(object isDead) { }
    private static JetPackType GetJetPackType(Dictionary<object, object> data) { return default; }
    private static VehicleBaseObject GetPickupPrefabName(Dictionary<object, object> data) { return default; }
}
