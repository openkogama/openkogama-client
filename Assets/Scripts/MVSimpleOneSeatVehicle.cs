using System;
using System.Collections.Generic;
using UnityEngine;
using WorldObjectTypes.VehicleEnergy;
using WorldObjectTypes.VehiclesBase.Shared;

public abstract class MVSimpleOneSeatVehicle : MVVehicleBase, ICurrentItemOwner
{
    public MVRuntimeDataVariableClampedFloat Health;
    public MVRuntimeDataVariable Modifiers;
    public MVRuntimeDataVariable CurrentItem;
    public MVRuntimeDataVariable IsFiring;
    private MVRuntimeDataVariableClampedFloat shield;
    protected EditableCubeModelWrapper editableCubeModelWrapper;
    protected float maxHealth;
    protected float previousHealth;

    public MVRuntimeDataVariableClampedFloat Shield { get => default; set { } }

    protected class LocalObjectsSimpleVehicle : MVVehicleBase.LocalObjectsBase
    {
        protected VehiclePickupOwner pickupOwner;
        protected PickupGUI pickupGUI;
        protected MVTriggerHandler triggerHandler;
        protected SimpleVehicleMotorBase vehicleMotor;
        private MVSimpleOneSeatVehicle owner;

        public override int Id { get => default; }
        protected override MVVehicleBase Owner { get => default; }

        public LocalObjectsSimpleVehicle(MVSimpleOneSeatVehicle vehicleBase, SmoothCharacterController smoothController, SimpleVehicleMotorBase motor) { }

        public override void Destroy() { }
        public override void Leave() { }
        public override void Enter() { }
        public override IInputToPlayerMovement FixedUpdate(IInputToPlayerMovement movementMap) { return default; }
        public override void RefillEnergy(VehicleEnergyRefill vehicleEnergyRefill) { }
        public override bool UsesEnergy() { return default; }
        public override void RollbackVehicleRefillEnergyPrediction(int spawnerId) { }
        public override InputToInGameAction Update(InputToInGameAction interactionInput) { return default; }
    }

    protected MVSimpleOneSeatVehicle(Dictionary<object, object> data, VehicleBaseObject _vehiclePrefab, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(ObjectPrefab), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void Select(Color color) { }
    public override void DeSelect() { }
    public override bool OnEnterObject(EditorStateMachine e) { return default; }
    public override bool OnExitObject(EditorStateMachine e) { return default; }
    public Dictionary<object, object> GetCurrentItemState() { return default; }
    public void SetCurrentItemState(Dictionary<object, object> aNewState) { }
}
