using System;
using MV.Common;
using UnityEngine;
using WorldObjectTypes.VehicleEnergy;

public abstract class SimpleVehicleMotorBase : MVRigidBody
{
    private ImpactState impactState = new ImpactState(new RuntimeEventType[3] { RuntimeEventType.VehicleImpact25, RuntimeEventType.VehicleImpact50, RuntimeEventType.VehicleImpact75 });
    protected MVMovableMotorState movableMotorState;
    protected MVInteractableBase interactableLocal;
    protected SmoothCharacterController smoothController;
    protected StuckEvaluator stuckEvaluator;
    protected VehicleEnergyContainer vehicleEnergyContainer;
    protected const float WaterProximityThreshold = 0.01f;
    protected const float WaterDownVelocity = 50f;
    protected const float WaterOffset = -0.6f;
    protected const float MaxUnderWaterYMovement = 40f;
    public Vector3 DirectInputMoveMap;
    public bool Jump;
    public bool HandleInput;

    protected MvCharacterController Controller => smoothController.Controller;
    public IVehicleCamera VehicleCamera { protected get; set; }
    public override bool Grounded => groundState.Grounded;

    protected SimpleVehicleMotorBase() { }

    public virtual void Init(SmoothCharacterController smoothController, VehicleInteractable interactableLocalParam, VehicleEnergyContainerConfig vehicleEnergyContainerConfig) { }

    public virtual void OnLocalVehicleLeave()
    {
        DirectInputMoveMap = Vector3.zero;
    }

    public virtual void OnLocalVehicleEnter() { }

    public bool IsStuck()
    {
        return stuckEvaluator.Update();
    }

    public abstract void VehicleUpdateFunction();

    public override void Reset()
    {
        base.Reset();
        smoothController.Reset();
    }

    protected override void SuspendImpactDamage() { }

    public void UpdateFunction()
    {
        smoothController.SmoothMove();
    }

    protected float WaterProximity() { return default; }
    protected static Vector3 ApplyWaterGravity(Vector3 velocity, float waterProximity, float deltaTime) { return default; }
    protected void DealImpactDamage(Vector3 curVelocity, Vector3 prevVelocity) { }
    protected void Move(Vector3 velocity, Vector3 baseVelocity, float deltaTime) { }

    public void RefillEnergy(VehicleEnergyRefill vehicleEnergyRefill)
    {
        vehicleEnergyContainer.RefillEnergy(vehicleEnergyRefill);
    }

    public bool UsesEnergy()
    {
        return vehicleEnergyContainer.UsingEnergy;
    }

    public void RollbackRefillEnergyPrediction(int spawnerId) { }
}
