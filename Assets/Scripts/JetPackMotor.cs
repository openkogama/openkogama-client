using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using WorldObjectTypes.VehicleEnergy;

public class JetPackMotor : MVRigidBody
{
    private const float VelocityConstant = 40f;
    private float thrust = 1500f;
    private const float ThrustLeaveMode = 1000f;
    private const float LeaveModeForward = 4.5f;
    private KeyValuePair<float, float> leaveModeRotationRange = new KeyValuePair<float, float>(100f, 400f);
    private const float RunSpeed = 12f;
    private const float SpeedSmoothing = 10f;
    private float speed;
    private AnimationCurve slopeSpeedMultiplier = new AnimationCurve(new Keyframe(-90f, 1f), new Keyframe(0f, 1f), new Keyframe(90f, 1f));
    private Vector3 velocityPrevFrame;
    private BounceState bounceState;
    private MVMovableMotorState movableMotorState;
    private ImpactState impactState = new ImpactState(RuntimeEventType.AvatarImpact25, RuntimeEventType.AvatarImpact50, RuntimeEventType.AvatarImpact75);
    private MVInteractableBase interactable;
    private MVInteractableBase vehicleInteractable;
    private const float JetpackAirFriction = 0.43f;
    private float waterProximity;
    private SmoothCharacterController smoothController;
    protected StuckEvaluator stuckEvaluator;
    public const bool DefaultVehicleEnergyOn = false;
    public const int DefaultVehicleEnergyStorage = 20;
    public const int MinVehicleEnergyStorage = 4;
    public const int MaxVehicleEnergyStorage = 45;
    public const int DefaultVehicleEnergyConsumption = 3;
    public const int MinVehicleEnergyConsumption = 1;
    public const int MaxVehicleEnergyConsumption = 8;
    private float thrustOutOfEnergyMax;
    private VehicleEnergyContainer vehicleEnergyContainer;
    private bool leaveMode;

    private MvCharacterController Controller => smoothController.Controller;
    public bool IsUnderWater => WaterProximity > 0.5f;
    public override Vector3 Velocity => Controller.Velocity / Time.fixedDeltaTime;

    public Vector3 Impulses
    {
        get
        {
            Vector3 zero = Vector3.zero;
            if (impulseVectors.Count == 0)
            {
                return zero;
            }
            foreach (Vector3 impulseVector in impulseVectors)
            {
                zero += impulseVector;
            }
            impulseVectors.Clear();
            return zero;
        }
    }

    public Vector3 InputMoveDirection { get; set; }
    public bool Thrust { get; set; }
    public bool InputRun { get; set; }

    public bool LeaveMode
    {
        get
        {
            return leaveMode;
        }
        set
        {
            leaveMode = value;
            if (leaveMode)
            {
                if (interactable is IMoveHitHandler)
                {
                    IMoveHitHandler moveHitHandler = (IMoveHitHandler)interactable;
                    MvCharacterController controller = Controller;
                    controller.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Remove(controller.OnControllerColliderHit, new Action<MVControllerColliderHit>(moveHitHandler.HandleMoveHit));
                }
                interactable = vehicleInteractable;
            }
        }
    }

    public override bool Grounded => groundState.Grounded;
    public float WaterProximity => waterProximity;
    public override bool IsMovementLocked { get; set; }
    public bool OutOfEnergy => vehicleEnergyContainer.OutOfEnergy;

    public struct JetPackMotorConfig
    {
        public AvatarInteractable interactableLocal;
        public VehicleInteractable vehicleInteractable;
        public SmoothCharacterController avatarController;
        public float thrustStrength;
        public float density;
        public VehicleEnergyContainerConfig vehicleEnergyContainerConfig;
        public float outOfEnergyThrustMax;
    }

    public JetPackMotor() { }

    protected override void SuspendImpactDamage()
    {
        impactState.SuspendImpactDamage();
    }

    public List<MVOverlapResult> GetOverlappingObjects()
    {
        return Controller.GetOverlappingObjects();
    }

    public bool IsStuck()
    {
        return stuckEvaluator.Update();
    }

    public void Init(MVRuntimeDataVariable jetMode, JetPackMotorConfig jetPackMotorConfig)
    {
        Init();
        AvatarInteractable interactableLocal = jetPackMotorConfig.interactableLocal;
        bounceState = new BounceState(interactableLocal);
        thrust = jetPackMotorConfig.thrustStrength;
        density = jetPackMotorConfig.density;
        thrustOutOfEnergyMax = jetPackMotorConfig.outOfEnergyThrustMax;
        smoothController = jetPackMotorConfig.avatarController;
        HashSet<int> worldIDsRecursive = worldObjectParent.WorldIDsRecursive;
        Controller.IgnoreWoIds = worldIDsRecursive;
        stuckEvaluator = new StuckEvaluator(Controller.GetOverlappingObjects);
        movableMotorState = new MVMovableMotorState();
        interactable = interactableLocal;
        MvCharacterController controller = jetPackMotorConfig.avatarController.Controller;
        controller.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Combine(controller.OnControllerColliderHit, new Action<MVControllerColliderHit>(interactableLocal.HandleMoveHit));
        MvCharacterController controller2 = jetPackMotorConfig.avatarController.Controller;
        controller2.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Combine(controller2.OnControllerColliderHit, new Action<MVControllerColliderHit>(bounceState.HandleMoveHit));
        MvCharacterController controller3 = jetPackMotorConfig.avatarController.Controller;
        controller3.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Combine(controller3.OnControllerColliderHit, new Action<MVControllerColliderHit>(impactState.HandleMoveHit));
        vehicleInteractable = jetPackMotorConfig.vehicleInteractable;
        vehicleEnergyContainer = base.gameObject.AddComponent<VehicleEnergyContainer>();
        vehicleEnergyContainer.Init(jetPackMotorConfig.vehicleEnergyContainerConfig);
        jetMode.OnChange = (MVRuntimeDataVariable.OnChangeDelegate)Delegate.Combine(jetMode.OnChange, (MVRuntimeDataVariable.OnChangeDelegate)((object jetModeVal) =>
        {
            OnJetModeChange((MVJetPack.JetModeType)jetModeVal);
        }));
    }

    private void OnJetModeChange(MVJetPack.JetModeType jetModeType)
    {
        vehicleEnergyContainer.ConsumesEnergy(jetModeType == MVJetPack.JetModeType.On || jetModeType == MVJetPack.JetModeType.Overheating);
    }

    public void FrameUpdate()
    {
        smoothController.SmoothMove();
    }

    public void FixedUpdateFunction(Quaternion setQuaternion, bool shouldSetRotation)
    {
        waterProximity = MVGameControllerBase.WaterPlaneManager.ComputeAvatarWaterProximity(Controller.gameObject.transform.position);
        if (!IsMovementLocked)
        {
            if (shouldSetRotation)
            {
                Controller.transform.rotation = setQuaternion;
            }
            Vector3 prevVelocity = velocityPrevFrame;
            Vector3 velocity = velocityPrevFrame;
            bool flag = movableMotorState.Move(velocity, Controller, Controller.Radius, groundState, out var movableVelocityVector);
            velocity = GetVelocity(velocity, movableVelocityVector);
            if (flag)
            {
                Move(velocity, Vector3.zero);
            }
            else
            {
                Move(velocity, movableVelocityVector);
            }
            velocityPrevFrame = Controller.Velocity / Time.fixedDeltaTime;
            if (!flag)
            {
                velocityPrevFrame -= movableVelocityVector;
            }
            DealImpactDamage(velocityPrevFrame, prevVelocity);
        }
    }

    private Vector3 GetVelocity(Vector3 velocity, Vector3 baseVelocity)
    {
        velocity -= velocity * (MathFunctions.Pow2(JetpackAirFriction) * Time.deltaTime);
        velocity = ApplyInputVelocityChange(velocity, baseVelocity);
        if (!groundState.Grounded)
        {
            velocity = ApplyGravity(velocity, velocityPrevFrame, interactable);
        }
        velocity = bounceState.ApplyBounceVelocity(velocity);
        if (Thrust)
        {
            ApplyJetImpulse(OutOfEnergy ? Mathf.Clamp(thrust, 0f, thrustOutOfEnergyMax) : thrust);
        }
        if (Thrust && LeaveMode)
        {
            ApplyJetImpulse(ThrustLeaveMode);
            Transform transform = base.transform;
            transform.RotateAround(Controller.Center + transform.position, Vector3.up, UnityEngine.Random.Range(leaveModeRotationRange.Key, leaveModeRotationRange.Value) * Time.deltaTime);
            velocity += transform.rotation * Vector3.forward * UnityEngine.Random.Range(0f, LeaveModeForward);
        }
        velocity = GetImpulse(velocity, interactable);
        velocity = MVRigidBody.VelocityDamping(velocity, 1f, interactable);
        return velocity;
    }

    private void ApplyJetImpulse(float jetpackThrust)
    {
        float num = Mathf.Clamp(Velocity.y, 0f, VelocityConstant);
        float num2 = (VelocityConstant - num) / VelocityConstant;
        AddImpulse(Vector3.up * (jetpackThrust * num2 * Time.fixedDeltaTime));
    }

    protected void DealImpactDamage(Vector3 curVelocity, Vector3 prevVelocity)
    {
        float num = impactState.UpdateImpactState(curVelocity, prevVelocity, interactable);
        if (num != 0f)
        {
            interactable.TakeDamage(num, null, PlayerKilledByType.Impact);
        }
    }

    private GroundChange Move(Vector3 velocity, Vector3 basevelocity)
    {
        Vector3 motion = (velocity + basevelocity) * Time.deltaTime;
        Controller.Move(motion);
        groundState.Update(Controller, velocity);
        return GroundChange.UnChanged;
    }

    private Vector3 ApplyInputVelocityChange(Vector3 velocity, Vector3 baseVelocity)
    {
        Vector3 vector = GetDesiredHorizontalVelocity();
        if (groundState.Grounded && !Thrust)
        {
            vector = MVRigidBody.AdjustGroundVelocityToNormal(vector, groundState.GroundNormal) + baseVelocity;
        }
        Vector3 vector2 = (vector - velocity) * (Time.fixedDeltaTime / 0.02f);
        vector2 *= MathFunctions.Pow2(JetpackAirFriction);
        velocity += vector2;
        return velocity;
    }

    private Vector3 GetDesiredHorizontalVelocity()
    {
        float num = interactable.HandleModifierEffect(AvatarModifierEffect.Speed, RunSpeed);
        float b = InputMoveDirection.magnitude * num;
        float t = SpeedSmoothing * Time.deltaTime;
        speed = Mathf.Lerp(speed, b, t);
        if (InputMoveDirection.magnitude == 0f)
        {
            speed = 0f;
        }
        if (groundState.Grounded)
        {
            float time = Mathf.Asin(velocityPrevFrame.normalized.y) * 57.29578f;
            speed *= slopeSpeedMultiplier.Evaluate(time);
        }
        return InputMoveDirection * speed;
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
