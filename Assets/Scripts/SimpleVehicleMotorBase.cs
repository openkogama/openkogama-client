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

    public virtual void Init(SmoothCharacterController smoothController, VehicleInteractable interactableLocalParam, VehicleEnergyContainerConfig vehicleEnergyContainerConfig)
    {
        this.smoothController = smoothController;
        MvCharacterController controller = Controller;
        controller.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Combine(controller.OnControllerColliderHit, new Action<MVControllerColliderHit>(interactableLocalParam.HandleMoveHit));
        MvCharacterController controller2 = smoothController.Controller;
        controller2.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Combine(controller2.OnControllerColliderHit, new Action<MVControllerColliderHit>(impactState.HandleMoveHit));
        movableMotorState = new MVMovableMotorState();
        stuckEvaluator = new StuckEvaluator(Controller.GetOverlappingObjects);
        vehicleEnergyContainer = base.gameObject.AddComponent<VehicleEnergyContainer>();
        vehicleEnergyContainer.Init(vehicleEnergyContainerConfig);
        vehicleEnergyContainer.ConsumesEnergy(consuming: true);
        interactableLocal = interactableLocalParam;
    }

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

    protected override void SuspendImpactDamage()
    {
        impactState.SuspendImpactDamage();
    }

    public void UpdateFunction()
    {
        smoothController.SmoothMove();
    }

    protected float WaterProximity()
    {
        return MVGameControllerBase.WaterPlaneManager.ComputeAvatarWaterProximity(base.gameObject.transform.position + Vector3.up * WaterOffset);
    }

    protected static Vector3 ApplyWaterGravity(Vector3 velocity, float waterProximity, float deltaTime)
    {
        velocity.y += deltaTime * WaterDownVelocity * waterProximity;
        if (velocity.y > 0f)
        {
            velocity.y = Mathf.Clamp(velocity.y, 0f, MaxUnderWaterYMovement);
        }
        return velocity;
    }

    protected void DealImpactDamage(Vector3 curVelocity, Vector3 prevVelocity)
    {
        float num = impactState.UpdateImpactState(curVelocity, prevVelocity, interactableLocal);
        if (num != 0f)
        {
            interactableLocal.TakeDamage(num, null, PlayerKilledByType.Impact);
        }
    }

    protected void Move(Vector3 velocity, Vector3 baseVelocity, float deltaTime)
    {
        Controller.Move((velocity + baseVelocity) * deltaTime);
        groundState.Update(Controller, velocity);
    }

    public void RefillEnergy(VehicleEnergyRefill vehicleEnergyRefill)
    {
        vehicleEnergyContainer.RefillEnergy(vehicleEnergyRefill);
    }

    public bool UsesEnergy()
    {
        return vehicleEnergyContainer.UsingEnergy;
    }

    public void RollbackRefillEnergyPrediction(int spawnerId)
    {
        vehicleEnergyContainer.RollbackPrediction(spawnerId);
    }
}
