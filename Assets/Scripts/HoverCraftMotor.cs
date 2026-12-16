using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using WorldObjectTypes.VehicleEnergy;

public class HoverCraftMotor : SimpleVehicleMotorBase
{
    private Vector3 velocityPrevFrame;
    private BounceState bounceState;
    public float thrustFactor = 15000f;
    public const int DefaultSpeed = 8;
    public static readonly List<float> speedDragXZMap = new List<float> { -1000f, -500f, -200f, -65f, -30f, -15f, -6f, -2f, -1.4f, -1f };
    private float dragCoefficientXZFromInit = -2f;
    public float dragCoefficientXZ = -2f;
    public float dragCoefficentUp = 10f;
    public float dragCoefficentDown = -50f;
    public float mass = 330f;
    public const float MinAngularSpeed = 0.5f;
    public const float MaxAngularSpeed = 6f;
    public const float DefaultAngularSpeed = 3.4f;
    public float angularSpeed = 3.4f;
    public const bool DefaultVehicleEnergyOn = false;
    public const int DefaultVehicleEnergyStorage = 55;
    public const int MinVehicleEnergyStorage = 10;
    public const int MaxVehicleEnergyStorage = 110;
    public const int DefaultVehicleEnergyConsumption = 6;
    public const int MinVehicleEnergyConsumption = 1;
    public const int MaxVehicleEnergyConsumption = 15;
    private const float OutOfEnergyAccelerationMax = 6.9f;
    private const float OutOfEnergyAccelerationMin = -6.9f;
    private const float MagnitudeDivider = 8f;
    private const float FrictionFactor = 10f;
    private const float HullRotationFactorClassic = 20f;
    private const float RecalibrateCameraFactor = 1.25f;
    private const string Horizontal = "Horizontal";
    private const float DriftCorrectionRotation = 10f;
    private const float VerticalThrustTime = 0.6f;
    private float availableVerticalThrustTime = 0.6f;
    private bool wasJumping;
    private const float StoppedJumpingTimeOut = 0.3f;
    private float stoppedJumpingTime;
    private const float RegenerationFactor = 0.6f;
    private bool isVerticalThrusting;
    public const float DefaultJumpForce = 4f;
    public const float MaxJumpForce = 20f;
    public const float MinJumpForce = 0f;
    private float jumpForce = 4f;

    public override Vector3 Velocity => velocityPrevFrame;
    public override bool IsMovementLocked { get; set; }

    public HoverCraftMotor() { }
    static HoverCraftMotor() { }

    public override void Init(SmoothCharacterController characterController, VehicleInteractable interactableLocalParam, VehicleEnergyContainerConfig vehicleEnergyContainerConfig) { }
    public override void Reset() { }
    public override void OnLocalVehicleLeave() { }

    public override void OnLocalVehicleEnter()
    {
        dragCoefficientXZ = dragCoefficientXZFromInit;
    }

    public override void VehicleUpdateFunction() { }
    private Vector3 GetVehicleVelocity(Vector3 velocity, Vector3 baseVelocity) { return default; }

    private Vector3 GetVehicleInputVelocity(Vector3 velocity)
    {
        return GetVehicleInputVelocityClassicCam(velocity);
    }

    private Vector3 GetVehicleInputVelocityClassicCam(Vector3 velocity) { return default; }
    private Vector3 PlatformerDriftCorrection(Vector3 velocity, Vector3 targetDir) { return default; }

    public static Vector3 RotateTowardsAroundY(Vector3 vec, Vector3 target, float speedInDegrees)
    {
        float num = 57.29578f * MathFunctions.SignedAngle(vec, target, Vector3.up);
        float num2 = Mathf.Abs(num);
        float num3 = speedInDegrees * Time.fixedDeltaTime;
        if (num3 > num2)
        {
            num3 = num2;
        }
        float num4 = 1f;
        if (num < 0f)
        {
            num4 = -1f;
        }
        Quaternion quaternion = Quaternion.Euler(0f, num4 * num3, 0f);
        return quaternion * vec;
    }

    private static Vector3 HoverCraftFrictionXZ(Vector3 velocity) { return default; }

    private Vector3 XZDrag(Vector3 velocityNormal, float velocitySquareMagnitude)
    {
        velocityNormal.y = 0f;
        Vector3 vector = velocityNormal;
        vector *= dragCoefficientXZ;
        return vector * velocitySquareMagnitude;
    }

    private Vector3 HullRotationDrag(Vector3 velocityNormal, float velocitySquareMagnitude, float hullRotationFactor)
    {
        velocityNormal.y = 0f;
        float num = DragCoefficientXZHullRotationFactor(velocityNormal, hullRotationFactor);
        Vector3 vector = velocityNormal;
        vector *= 0f - num;
        return vector * velocitySquareMagnitude;
    }

    private Vector3 VerticalDrag(Vector3 velocityNormal, float velocitySquareMagnitude)
    {
        velocityNormal.x = 0f;
        velocityNormal.z = 0f;
        if (velocityNormal.y > 0f && !isVerticalThrusting)
        {
            velocityNormal.y *= dragCoefficentUp;
        }
        if (velocityNormal.y <= 0f && !isVerticalThrusting)
        {
            velocityNormal.y *= dragCoefficentDown;
        }
        return velocityNormal * velocitySquareMagnitude;
    }

    private Vector3 HandleVerticalThrust(Vector3 velocity) { return default; }

    private float DragCoefficientXZHullRotationFactor(Vector3 velocity, float hullRotationFactor)
    {
        velocity.Normalize();
        return Mathf.Abs(Vector3.Dot(Controller.transform.rotation * Vector3.right, velocity)) * hullRotationFactor;
    }

    public void UpdateConfiguration(Dictionary<object, object> data) { }
}
