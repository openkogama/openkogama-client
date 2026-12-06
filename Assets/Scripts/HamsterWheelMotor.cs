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

    public override void Init(SmoothCharacterController smoothCharacterController, VehicleInteractable interactableLocalParam, VehicleEnergyContainerConfig vehicleEnergyContainerConfig) { }

    public override void VehicleUpdateFunction()
    {
        Vector3 vector = curVelocity;
        Vector3 velocity = curVelocity;
        bool flag = movableMotorState.Move(velocity, Controller, Controller.Radius, groundState, out var movableVelocityVector);
        velocity = GetVehicleVelocity(velocity, movableVelocityVector);
        if (flag)
        {
            Move(velocity, Vector3.zero);
        }
        else
        {
            Move(velocity, movableVelocityVector);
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
        impactState.prevVelocityChangeVector = Vector3.zero;
        curVelocity = Vector3.zero;
        Controller.Velocity = Vector3.zero;
    }

    private Vector3 GetVehicleVelocity(Vector3 velocity, Vector3 baseVelocity)
    {
        return GetVehicleVelocityClassicCam(velocity, baseVelocity);
    }

    private Vector3 GetVehicleVelocityClassicCam(Vector3 velocity, Vector3 movableVelocity)
    {
        float num = interactable.HandleModifierEffect(AvatarModifierEffect.Speed, maxSpeed);
        velocity -= (velocity - 0.98f * velocity) * (Time.fixedDeltaTime / 0.02f);
        if (HandleInput)
        {
            Controller.transform.Rotate(Vector3.up, Time.fixedDeltaTime * angularSpeed * MVInputWrapper.GetAxisWithoutSensitivity("Horizontal") * 57.29578f, Space.World);
        }
        if (Mathf.Abs(DirectInputMoveMap.z) > 0f || (double)Mathf.Abs(DirectInputMoveMap.x) > 0.0)
        {
            Quaternion quaternion = Quaternion.Euler(0f, VehicleCamera.RotationAroundY, 0f);
            Quaternion quaternion2 = Quaternion.Slerp(Controller.transform.rotation, Controller.transform.rotation * quaternion, Time.fixedDeltaTime * recalibrateCameraFactor);
            float b = Quaternion.Angle(quaternion2, Controller.transform.rotation);
            Controller.transform.rotation = quaternion2;
            VehicleCamera.RotationAroundY = Mathf.Lerp(VehicleCamera.RotationAroundY, b, Time.fixedDeltaTime * recalibrateCameraFactor);
        }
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
            if (speed > minSpeed)
            {
                speed -= 48f * Time.fixedDeltaTime;
            }
            if (speed < minSpeed)
            {
                speed = minSpeed;
            }
        }
        if (DirectInputMoveMap.z == 0f)
        {
            speed = 0f;
        }
        Vector3 vector = transform.forward * speed * Time.fixedDeltaTime;
        velocity += vector;
        float num2 = WaterProximity();
        velocity = ((!(num2 > waterProximityThresshold)) ? ApplyGravity(velocity, curVelocity, interactableLocal) : ApplyWaterGravity(velocity, num2));
        velocity = bounceState.ApplyBounceVelocityMaterials(velocity);
        velocity = jumpState.ApplyJumping(interactableLocal, groundState, density, 0f, Jump, velocity, movableVelocity);
        velocity = GetImpulse(velocity, interactableLocal);
        return velocity;
    }
}
