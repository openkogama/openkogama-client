using System;
using MV.Common;
using UnityEngine;
using WorldObjectTypes.VehicleEnergy;

public class HamsterWheelMotor : SimpleVehicleMotorBase
{
    private HamsterWheelBounceState bounceState;
    private JumpState jumpState;
    private Vector3 curVelocity = Vector3.zero;
    private float speed;
    private const float MaxSpeed = 38.8f;
    private const float MinSpeed = -10f;
    private const float AccelerationSpeed = 48f;
    private const float AngularSpeed = 1.4f;
    private const float RecalibrateCameraFactor = 1.05f;
    public const bool DefaultVehicleEnergyOn = false;
    public const int DefaultVehicleEnergyStorage = 35;
    public const int MinVehicleEnergyStorage = 10;
    public const int MaxVehicleEnergyStorage = 75;
    public const int DefaultVehicleEnergyConsumption = 4;
    public const int MinVehicleEnergyConsumption = 2;
    public const int MaxVehicleEnergyConsumption = 11;
    private MVInteractableBase interactable;

    public override Vector3 Velocity => curVelocity;
    public override bool IsMovementLocked { get; set; }

    public HamsterWheelMotor() { }

    public override void Init(SmoothCharacterController smoothCharacterController, VehicleInteractable interactableLocalParam, VehicleEnergyContainerConfig vehicleEnergyContainerConfig)
    {
        density = 1.5f;
        base.Init(smoothCharacterController, interactableLocalParam, vehicleEnergyContainerConfig);
        bounceState = new HamsterWheelBounceState(interactableLocalParam);
        interactable = interactableLocalParam;
        MvCharacterController controller = smoothCharacterController.Controller;
        controller.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Combine(controller.OnControllerColliderHit, new Action<MVControllerColliderHit>(bounceState.HandleMoveHit));
        jumpState = new JumpState(3f);
        MVGroundState mVGroundState = groundState;
        mVGroundState.OnGroundChange = (Action<GroundChange>)Delegate.Combine(mVGroundState.OnGroundChange, new Action<GroundChange>(jumpState.UpdateJumpState));
        MvCharacterController controller2 = smoothCharacterController.Controller;
        controller2.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Combine(controller2.OnControllerColliderHit, new Action<MVControllerColliderHit>(jumpState.HandleMoveHit));
    }

    public override void VehicleUpdateFunction()
    {
        Vector3 vector = curVelocity;
        Vector3 velocity = curVelocity;
        bool flag = movableMotorState.Move(velocity, Controller, Controller.Radius, groundState, out Vector3 movableVelocityVector);
        velocity = GetVehicleVelocity(velocity, movableVelocityVector);
        if (flag)
        {
            Move(velocity, Vector3.zero, Time.deltaTime);
        }
        else
        {
            Move(velocity, movableVelocityVector, Time.deltaTime);
        }
        curVelocity = Controller.Velocity / Time.fixedDeltaTime;
        if (!flag)
        {
            curVelocity -= movableVelocityVector;
        }
        DealImpactDamage(curVelocity * 0.5f, vector * 0.5f);
    }

    public override void Reset()
    {
        base.Reset();
        curVelocity = Vector3.zero;
        Controller.Velocity = Vector3.zero;
    }

    private Vector3 GetVehicleVelocity(Vector3 velocity, Vector3 baseVelocity)
    {
        return GetVehicleVelocityClassicCam(velocity, baseVelocity);
    }

    private Vector3 GetVehicleVelocityClassicCam(Vector3 velocity, Vector3 movableVelocity)
    {
        float num = interactable.HandleModifierEffect(AvatarModifierEffect.Speed, 38.8f);
        velocity -= (velocity - 0.98f * velocity) * (Time.fixedDeltaTime / 0.02f);
        if (HandleInput)
        {
            Controller.transform.Rotate(Vector3.up, Time.fixedDeltaTime * 1.4f * MVInputWrapper.GetAxisWithoutSensitivity("Horizontal") * 57.29578f, Space.World);
        }
        if (Mathf.Abs(DirectInputMoveMap.z) > 0f || Mathf.Abs(DirectInputMoveMap.x) > 0f)
        {
            Quaternion quaternion = Quaternion.Euler(0f, VehicleCamera.RotationAroundY, 0f);
            Transform transform = Controller.transform;
            Quaternion rotation = transform.rotation;
            Quaternion quaternion2 = Quaternion.Slerp(rotation, rotation * quaternion, Time.fixedDeltaTime * 1.05f);
            float b = Quaternion.Angle(quaternion2, rotation);
            transform.rotation = quaternion2;
            VehicleCamera.RotationAroundY = Mathf.Lerp(VehicleCamera.RotationAroundY, b, Time.fixedDeltaTime * 1.05f);
        }
        bool outOfEnergy = vehicleEnergyContainer.OutOfEnergy;
        if (DirectInputMoveMap.z > 0f)
        {
            if (speed < num)
            {
                speed += 48f * Time.fixedDeltaTime;
            }
            if (speed > num)
            {
                speed = num;
            }
        }
        if (DirectInputMoveMap.z < 0f)
        {
            if (speed > -10f)
            {
                speed -= 48f * Time.fixedDeltaTime;
            }
            if (speed < -10f)
            {
                speed = -10f;
            }
        }
        if (DirectInputMoveMap.z == 0f)
        {
            speed = 0f;
        }
        else if (outOfEnergy)
        {
            speed = Mathf.Clamp(speed, 0f, 5f);
        }
        else
        {
            vehicleEnergyContainer.Consume();
        }
        Vector3 vector = base.transform.forward * (speed * Time.fixedDeltaTime);
        velocity += vector;
        float num2 = WaterProximity();
        velocity = ((!(num2 > 0.01f)) ? ApplyGravity(velocity, curVelocity, interactableLocal) : ApplyWaterGravity(velocity, num2, Time.deltaTime));
        velocity = bounceState.ApplyBounceVelocityMaterials(velocity);
        if (!outOfEnergy)
        {
            velocity = jumpState.ApplyJumping(interactableLocal, groundState, density, 0f, Jump, velocity, movableVelocity);
        }
        velocity = GetImpulse(velocity, interactableLocal);
        return velocity;
    }
}
