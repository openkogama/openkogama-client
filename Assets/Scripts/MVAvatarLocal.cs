using System;
using System.Collections.Generic;
using Assets.Scripts.Network.Player.SpawnRoles.SpawnRoleData.Mediator;
using Assets.Scripts.Tools;
using MV.Common;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using MV.WorldObject.MetaData;
using UnityEngine;

public class MVAvatarLocal : MVAvatar, ILocalObject, IBulletImpactVisualizer, ICurrentItemOwner, ISpawnRoleLocal
{
    public Action<float, MVPlayer, PlayerKilledByType> OnDamageTaken;
    public Action<float, MVPlayer> OnHealing;
    protected SpawnRoleDataReceiver spawnRoleDataReceiver;
    private string currAnim;
    private const float exitVehicleMomentumModifier = 7f;
    private AvatarMotor avatarMotor;
    private AvatarInteractable interactableLocal;
    private UseInteractorHandler useInteractorHandler;
    private MVTriggerHandler triggerHandler;
    private AvatarEquipable avatarEquipable;
    private AvatarPickupOwner pickupOwner;
    private PickupGUI pickupGUI;
    private MVRigidBody vehicleRigidBody;
    private AvatarLocalModes avatarLocalModes;
    private AvatarRespawnHandler avatarRespawnHandler;
    private Action<int, int, PlayerKilledByType> OnKilled;
    private Action OnSuicide;
    private float previousHealth;
    private float previousShield;
    private float boostedHealthMultiplier;
    private int defaultBaseMaxHealth;
    private bool suspended;
    private int spawnWorldObjectId;

    private Vector3 LookAtPos { get => default; }
    public AvatarInteractable InteractableLocal { get => default; }
    public override Vector3 VelocityAbsolute { get => default; }
    public AvatarPickupOwner PickupOwner { get => default; }
    public bool ForceRotateAvatarToFiringDirection { private get; set; }
    public MVRigidBody RigidBody { get => default; }
    public bool IsEnteringVehicle { get => default; }
    public bool IsInVehicle { get => default; }
    public Bounds Bounds { get => default; }
    public ColliderCollection TriggingColliders { get => default; }
    public AvatarMotor AvatarMotor { get => default; }
    public bool InFirstPersonGunMode { get => default; }
    public override Vector3 VelocityRelative { get => default; }
    public KogamaSettingWrapperBase Settings { get => default; }
    public int BaseMaxHealth { get => default; set { } }
    private AvatarLocal AvatarLocal { get => default; }
    public int SpawnId { private get => default; set { } }
    int ILocalObject.Id { get => default; }
    int ISpawnRoleLocal.Id { get => default; }

    private class AvatarLocalModes
    {
        private readonly Dictionary<AvatarRuntimeState, AvatarMode> avatarModes;
        private AvatarMode currentMode;
        private AvatarRuntimeState currentState;

        public AvatarMode CurrentMode { get => default; }
        public AvatarRuntimeState CurrentState { get => default; }

        public AvatarLocalModes(MVAvatarLocal avatar) { }

        public void FrameUpdate(InputToInGameAction interactionMap) { }
        public void FixedUpdate(IInputToPlayerMovement movementMap) { }
        public void SetMode(AvatarRuntimeState mode) { }
        public void SetToStartMode() { }
        private AvatarRuntimeState GetStartState() { return default; }
        public bool HasDied() { return default; }
    }

    public abstract class AvatarMode
    {
        protected readonly MVAvatarLocal mvAvatar;
        public int modeTypes;

        protected AvatarMode(MVAvatarLocal mvAvatar, int modeTypes) { }

        public abstract void DeActivate(AvatarRuntimeState toMode);
        public abstract void FixedUpdate(IInputToPlayerMovement movementMap);
        public abstract void FrameUpdate(InputToInGameAction interactionMap);
        public virtual void Activate(AvatarRuntimeState fromMode) { }
        private void SetModeTypes() { }
    }

    protected class DeadMode : AvatarMode
    {
        protected float deadTime;
        protected float deadInterval;
        private bool setDeadCamDelayed;
        private readonly AvatarInputControllerDead inputController;

        private class AvatarInputControllerDead : IMotorAPI
        {
            private Quaternion rot;

            public Vector3 Direction { get => default; set { } }
            public Quaternion Rotation { get => default; set { } }
            public bool Jump { get => default; }

            public AvatarInputControllerDead() { }
        }

        public DeadMode(MVAvatarLocal mvAvatar) : base(default(MVAvatarLocal), default(int)) { }

        public override void Activate(AvatarRuntimeState fromMode) { }
        private void HandleDeathBriefingPause(int localPlayerActorNr, int dmgDealerActorNr, PlayerKilledByType damageType) { }
        private void HandleDeathBriefingPause() { }
        private void HandleResetUIPause() { }
        public override void DeActivate(AvatarRuntimeState toMode) { }
        public override void FixedUpdate(IInputToPlayerMovement movementMap) { }
        public override void FrameUpdate(InputToInGameAction interactionMap) { }
        public bool HasDied() { return default; }
        private void RevivePlayer() { }
        private void OnEnterEditMode() { }
    }

    public abstract class EditAvatarModeBase : AvatarMode
    {
        protected EditAvatarModeBase(MVAvatarLocal mvAvatar, int modeTypes) : base(default(MVAvatarLocal), default(int)) { }

        protected void SetToEditMode() { }
    }

    public class GhostMode : AvatarMode
    {
        private bool haveSetTransparency;

        public GhostMode(MVAvatarLocal mvAvatar) : base(default(MVAvatarLocal), default(int)) { }

        public override void Activate(AvatarRuntimeState fromMode) { }
        public override void DeActivate(AvatarRuntimeState toMode) { }
        public override void FrameUpdate(InputToInGameAction interactionMap) { }
        public override void FixedUpdate(IInputToPlayerMovement movementMap) { }
        private void ResetCamera() { }
        private void SendNotification() { }
        private void OnEnterEditMode() { }
        private IAvatarInputController CreateInputController() { return default; }
    }

    protected class LobbyMode : AvatarMode
    {
        public LobbyMode(MVAvatarLocal mvAvatar) : base(default(MVAvatarLocal), default(int)) { }

        public override void Activate(AvatarRuntimeState fromMode) { }
        public override void DeActivate(AvatarRuntimeState toMode) { }
        public override void FixedUpdate(IInputToPlayerMovement movementMap) { }
        public override void FrameUpdate(InputToInGameAction interactionMap) { }
    }

    protected class ReviveMode : AvatarMode
    {
        protected float deadTime;
        protected float reviveInterval;
        private bool reviveElapsed;
        private bool setDeadCamDelayed;
        private AvatarInputControllerDead inputController;

        private class AvatarInputControllerDead : IMotorAPI
        {
            private Quaternion rot;

            public Vector3 Direction { get => default; set { } }
            public Quaternion Rotation { get => default; set { } }
            public bool Jump { get => default; }

            public AvatarInputControllerDead() { }
        }

        public ReviveMode(MVAvatarLocal mvAvatar) : base(default(MVAvatarLocal), default(int)) { }

        public override void Activate(AvatarRuntimeState fromMode) { }
        public override void DeActivate(AvatarRuntimeState toMode) { }
        public override void FixedUpdate(IInputToPlayerMovement movementMap) { }
        public override void FrameUpdate(InputToInGameAction interactionMap) { }
        private void NoButtonPressed() { }
        private void OnEnterEditMode() { }
    }

    protected class ReviveWaitMode : AvatarMode
    {
        public ReviveWaitMode(MVAvatarLocal mvAvatar) : base(default(MVAvatarLocal), default(int)) { }

        public override void Activate(AvatarRuntimeState fromMode) { }
        public override void DeActivate(AvatarRuntimeState toMode) { }
        public override void FrameUpdate(InputToInGameAction interactionMap) { }
        public override void FixedUpdate(IInputToPlayerMovement movementMap) { }
    }

    public class TimeAttackFlagDebriefingMode : AvatarMode
    {
        private readonly IAvatarInputController avatarInputController;
        private bool isInDebriefing;
        private Transform flagTransform;
        private Quaternion currentDirectionRotation;
        private float lastAngle;
        private float directionInterpolationStartTime;
        private const float walkAroundFlagAngle = 80f;
        private const float walkFromFlagAngle = 100f;
        private const float walkTowardsFlagAngle = 20f;
        private const float walkAroundCircleMinRadius = 1f;
        private const float walkAroundCircleMaxRadius = 1.3f;
        private const float maxFallBelow = 200f;
        private const float interpolationDuration = 0.4f;

        public TimeAttackFlagDebriefingMode(MVAvatarLocal mvAvatar) : base(default(MVAvatarLocal), default(int)) { }

        public override void Activate(AvatarRuntimeState fromMode) { }
        public override void DeActivate(AvatarRuntimeState toMode) { }
        public override void FrameUpdate(InputToInGameAction interactionMap) { }
        public override void FixedUpdate(IInputToPlayerMovement movementMap) { }
        private IAvatarInputController CreateInputController() { return default; }
        private Transform GetClosestTimeAttackFlag() { return default; }
        private Vector3 GetAvatarMoveDirection() { return default; }
        private Vector3 RotateDirection(Vector3 direction, float angle) { return default; }
        private void OnEnterTimeAttackFlagDebriefing(int score) { }
        private void OnExitTimeAttackFlagDebriefing() { }
        private void DieByFalling() { }
    }

    protected class WaitMode : AvatarMode
    {
        private readonly IAvatarInputController avatarInputController;

        public WaitMode(MVAvatarLocal mvAvatar) : base(default(MVAvatarLocal), default(int)) { }

        public override void Activate(AvatarRuntimeState fromMode) { }
        public override void DeActivate(AvatarRuntimeState toMode) { }
        public override void FrameUpdate(InputToInGameAction interactionMap) { }
        public override void FixedUpdate(IInputToPlayerMovement movementMap) { }
        private void ResetCamera() { }
        private void SendNotification() { }
        private IAvatarInputController CreateInputController() { return default; }
    }

    protected class WalkMode : AvatarMode
    {
        private const float maxFallBelow = 200f;
        private const float respawnTimeOut = 2f;
        private readonly IAvatarInputController avatarInputController;
        private bool isFiring;
        private bool isJumping;
        private bool storedIsHandEquipableValue;
        private readonly AvatarSound avatarSound;
        private readonly float swimStartProximity;
        private float prevWaterProximity;

        private bool IsSwimming { get => default; }

        public WalkMode(MVAvatarLocal mvAvatar) : base(default(MVAvatarLocal), default(int)) { }

        public override void Activate(AvatarRuntimeState fromMode) { }
        public override void DeActivate(AvatarRuntimeState toMode) { }
        public override void FrameUpdate(InputToInGameAction interactionMap) { }
        private void HandleUseInteractionUpdate(InputToInGameAction interactionMap) { }
        private void HandlePickupUpdate(InputToInGameAction interactionMap) { }
        private void HandleFireItem(InputToInGameAction interactionMap, bool isItemHolstered) { }
        private void HandlePointingItem(InputToInGameAction interactionMap, bool isItemHand, bool isItemHolstered) { }
        private void HandleHolsteringItem(InputToInGameAction interactionMap, bool isItemHand, bool isItemHolstered) { }
        private void HandleDroppingItem(InputToInGameAction interactionMap, bool isItemHand, bool isItemHolstered) { }
        private bool IsInJetpack() { return default; }
        public override void FixedUpdate(IInputToPlayerMovement movementMap) { }
        private void HandleFocus() { }
        private void HandleStuck() { }
        private void DieByFalling() { }
        private void OnHandleFiring(bool isFiring) { }
        private void HandleWaterplane() { }
        private void SetAnimationState(Vector3 moveDirection) { }
        private IAvatarInputController CreateInputController() { return default; }
    }

    private delegate void SpawnRoleDataReceiverActionDelegate(SpawnRoleDataReceiver spawnRoleDataReceiver);

    public MVAvatarLocal(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(GameObject), default(Dictionary<int, MVWorldObjectClient>)) { }

    public bool IsSpawnRoleActive() { return default; }
    public bool IsPlaying() { return default; }
    public bool HasDied() { return default; }
    public float GetColliderRadius() { return default; }
    public override void Initialize() { }
    private void OnResume() { }
    private void OnObserve() { }
    public void Activate(int idFrom, SpawnRoleDataReceiver spawnRoleDataReceiver, Vector3 position, Quaternion rotation) { }
    private void SubscribeToExternalEvents() { }
    private void UnsubscribeFromExternalEvents() { }
    public void DeActivate(int idTo, SpawnRoleDataReceiver spawnRoleDataReceiver) { }
    private void SetupSpawnroleReceiver(SpawnRoleDataReceiver spawnRoleDataReceiver) { }
    public void Suspend() { }
    public void UnSuspend() { }
    public void SetMode(AvatarRuntimeState localMode) { }
    public void SetCharacterController(SmoothCharacterController characterController) { }
    public void LeaveVehicle(bool leaveBecauseOfServer) { }
    private void SpawnRoleDataReceiverAction(SpawnRoleDataReceiverActionDelegate spawnRoleDataReceiverActionDelegate) { }
    public override void BeforeVehicleEntered() { }
    public override void OnEnterVehicle() { }
    public override void OnLeaveVehicle() { }
    public InputToInGameAction Update(InputToInGameAction interactionMap) { return default; }
    public IInputToPlayerMovement FixedUpdate(IInputToPlayerMovement movementMap) { return default; }
    public Dictionary<object, object> GetCurrentItemState() { return default; }
    public void SetCurrentItemState(Dictionary<object, object> aNewState) { }
    public void VisualizeBulletImpact(VoxelHit voxelHit, Ray lineOfFire, int shooterActorNumber, float damage = 100f) { }
    public void SetAnimation(string animationState) { }
    protected override void OnSeatedChanged(bool isSeated) { }
    protected override void AvatarStateChangedHandler(object a) { }
    protected override void AttachBody(MVBody newBody) { }
    private void AvatarCommandsPlayModeOnOnRemoveFromGame() { }
    private void AvatarCommandsPlayModeOnOnWinningConditionIntermediateDebriefing(WinningConditionType winningConditionType) { }
    private void AvatarCommandsOnSetToSpawnPoint() { }
    private void AvatarCommandsPlayModeOnOnSpawn() { }
    private void AvatarCommandsOnRespawn() { }
    private void AvatarCommandsOnSetToSpawnMode() { }
    private void AvatarCommandsPlayModeOnOnReadyScreenShot() { }
    private void GameStateTypeOnOnChange(MVGameStateType gameStateType) { }
    private void GameEventManagerOnOnXpRewarded(int obj) { }
    private void OnSetRespawnWhenPossible() { }
    private void OnSetSpawnAsGhost() { }
    private void OnSetToDeadMode() { }
    private void GameEventManagerOnOnFirstTimeEvent(FirstTimeEvent firstTimeEvent) { }
    private void OnHolsteredChanged(bool obj) { }
    private void OnUnequip(object sender, EventArgs e) { }
    public bool IsEquipped(AvatarItemType avatarItemType) { return default; }
    private void KillSelf() { }
    private void SetToSpawnTransform() { }
    private void ResetAvatar() { }
    private int GetBoostedHealth(int unBoostedMaxHealth) { return default; }
    private void OnHealthBoostedChanged() { }
    private void UpdateMaxHealth() { }
    private void Die() { }
    private void OnRespawn() { }
    private void SetTransform(Vector3 position, Quaternion rotation) { }
    private void InitializeShield() { }
    private void OnDisableVehicles(object sender, EventArgs args) { }
    private void OnCameraScale(object sender, ScaleArgs args) { }
    private void InitializeHealth() { }
    private void Suicide() { }
    private Vector3 CalculateVehicleExitMomentum(Vector3 velocity) { return default; }
    private void RelayDamageEvent(float amount, MVPlayer damageDealer, PlayerKilledByType damageType) { }
    private void RelayHealingEvent(float amount, MVPlayer healer) { }
    private void RelayNewSafePosition(Vector3 lastSafePosition) { }
    private void AvatarCommandsOnMoveBodyToSafeSpot(int safeSpotIndex) { }
    private void AvatarCommandsOnSpawnAtSafeSpot(int safeSpotIndex) { }
    private void OnEquipItem(PickupItem equippeditem) { }
    private Transform GetSpawnTransform() { return default; }
    private void OnCheckpointReachedResetRevive() { }
    private bool IsInTempTier() { return default; }
    private GamePassTier GetTierRequirement() { return default; }
    private new void OnPositionChanged(MVWorldObjectClient wo, PositionChangedEventArgs positionChangedEventArgs) { }
    private void OnRotationChanged(MVWorldObjectClient wo, RotationChangedEventArgs rotationChangedEventArgs) { }
    private void OnScaleChanged(MVWorldObjectClient wo, ScaleChangedEventArgs scaleChangedEventArgs) { }
    protected override void OnCurrentPickupChange(object newPickupDataData) { }
    private void HandleBlinkerVisibility() { }
    public void SetLocalAvatarEarsState(bool activeState) { }
}
