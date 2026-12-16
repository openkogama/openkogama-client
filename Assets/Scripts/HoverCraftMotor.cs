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

    public override void Init(SmoothCharacterController characterController, VehicleInteractable interactableLocalParam, VehicleEnergyContainerConfig vehicleEnergyContainerConfig)
    {
        base.Init(characterController, interactableLocalParam, vehicleEnergyContainerConfig);
        bounceState = new BounceState(interactableLocalParam);
        MvCharacterController controller = characterController.Controller;
        controller.OnControllerColliderHit = (Action<MVControllerColliderHit>)Delegate.Combine(controller.OnControllerColliderHit, new Action<MVControllerColliderHit>(bounceState.HandleMoveHit));
        density = 1.3f;
    }

    public override void Reset()
    {
        base.Reset();
        velocityPrevFrame = Vector3.zero;
        Controller.Velocity = Vector3.zero;
    }

    public override void OnLocalVehicleLeave()
    {
        base.OnLocalVehicleLeave();
        dragCoefficientXZ = speedDragXZMap[8];
    }

    public override void OnLocalVehicleEnter()
    {
        dragCoefficientXZ = dragCoefficientXZFromInit;
    }

    public override void VehicleUpdateFunction()
    {
        Vector3 prevVelocity = velocityPrevFrame;
        Vector3 velocity = velocityPrevFrame;
        bool flag = movableMotorState.Move(velocity, Controller, Controller.Radius, groundState, out Vector3 movableVelocityVector);
        velocity = GetVehicleVelocity(velocity, movableVelocityVector);
        if (flag)
        {
            Move(velocity, Vector3.zero, Time.fixedDeltaTime);
        }
        else
        {
            Move(velocity, movableVelocityVector, Time.fixedDeltaTime);
        }
        velocityPrevFrame = Controller.Velocity / Time.fixedDeltaTime;
        if (!flag)
        {
            velocityPrevFrame -= movableVelocityVector;
        }
        DealImpactDamage(velocityPrevFrame, prevVelocity);
    }

    private Vector3 GetVehicleVelocity(Vector3 velocity, Vector3 baseVelocity)
    {
        velocity = GetVehicleInputVelocity(velocity);
        float num = WaterProximity();
        if (num > 0.01f)
        {
            velocity = ApplyWaterGravity(velocity, num, Time.fixedDeltaTime);
        }
        else if (!groundState.Grounded)
        {
            if (isVerticalThrusting)
            {
                density = 0.2f;
            }
            velocity = ApplyGravity(velocity, velocityPrevFrame, interactableLocal);
            density = 1.3f;
        }
        velocity = bounceState.ApplyBounceVelocity(velocity);
        velocity = GetImpulse(velocity, interactableLocal);
        velocity = MVRigidBody.VelocityDamping(velocity, 1f, interactableLocal);
        return velocity;
    }

    private Vector3 GetVehicleInputVelocity(Vector3 velocity)
    {
        return GetVehicleInputVelocityClassicCam(velocity);
    }

    private Vector3 GetVehicleInputVelocityClassicCam(Vector3 velocity)
    {
        velocity = HoverCraftFrictionXZ(velocity);
        if (HandleInput)
        {
            Controller.transform.Rotate(Vector3.up, Time.fixedDeltaTime * 57.29578f * angularSpeed * DirectInputMoveMap.x * Mathf.Abs(MVInputWrapper.GetAxisWithoutSensitivity(Horizontal)), Space.World);
        }
        if (Mathf.Abs(DirectInputMoveMap.z) > 0f || Mathf.Abs(DirectInputMoveMap.x) > 0f)
        {
            Quaternion quaternion = Quaternion.Euler(0f, VehicleCamera.RotationAroundY, 0f);
            Quaternion rotation = Controller.transform.rotation;
            Quaternion quaternion2 = Quaternion.Slerp(rotation, rotation * quaternion, Time.fixedDeltaTime * 1.25f);
            float b = Quaternion.Angle(quaternion2, Controller.transform.rotation);
            Controller.transform.rotation = quaternion2;
            VehicleCamera.RotationAroundY = Mathf.Lerp(VehicleCamera.RotationAroundY, b, Time.fixedDeltaTime * 1.25f);
        }
        Vector3 directInputMoveMap = DirectInputMoveMap;
        directInputMoveMap.x = 0f;
        if (directInputMoveMap.z != 0f && !vehicleEnergyContainer.OutOfEnergy)
        {
            vehicleEnergyContainer.Consume();
        }
        directInputMoveMap = Controller.transform.rotation * directInputMoveMap;
        if (groundState.Grounded)
        {
            directInputMoveMap = MVRigidBody.AdjustGroundVelocityToNormal(directInputMoveMap, groundState.GroundNormal);
        }
        Vector3 normalized = velocity.normalized;
        float sqrMagnitude = new Vector3(0f, velocity.y, 0f).sqrMagnitude;
        float sqrMagnitude2 = new Vector3(velocity.x, 0f, velocity.z).sqrMagnitude;
        Vector3 vector = VerticalDrag(normalized, sqrMagnitude);
        Vector3 vector2 = XZDrag(normalized, sqrMagnitude2);
        Vector3 vector3 = HullRotationDrag(normalized, sqrMagnitude2, 20f);
        Vector3 vector4 = directInputMoveMap * interactableLocal.HandleModifierEffect(AvatarModifierEffect.Speed, thrustFactor);
        Vector3 vector5 = (vector4 + vector2 + vector + vector3) / mass;
        if (!vehicleEnergyContainer.OutOfEnergy || sqrMagnitude2 <= 30f)
        {
            velocity += vector5 * Time.fixedDeltaTime;
            velocity = HandleVerticalThrust(velocity);
        }
        return velocity;
    }

    private Vector3 PlatformerDriftCorrection(Vector3 velocity, Vector3 targetDir)
    {
        Vector3 vec = velocity;
        vec.y = 0f;
        float magnitude = vec.magnitude;
        vec.Normalize();
        vec = RotateTowardsAroundY(vec, targetDir, 10f);
        vec *= magnitude;
        velocity.x = vec.x;
        velocity.z = vec.z;
        return velocity;
    }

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

    private static Vector3 HoverCraftFrictionXZ(Vector3 velocity)
    {
        Vector3 vector = velocity;
        vector.y = 0f;
        float magnitude = vector.magnitude;
        if (magnitude < 0.001f)
        {
            velocity.x = 0f;
            velocity.z = 0f;
            return velocity;
        }
        float num = 1f / (magnitude / 8f + 1f);
        Vector3 vector2 = vector.normalized * (Time.fixedDeltaTime * num * 10f);
        if (vector2.sqrMagnitude > vector.sqrMagnitude)
        {
            vector2 = vector;
        }
        velocity -= vector2;
        return velocity;
    }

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

    private Vector3 HandleVerticalThrust(Vector3 velocity)
    {
        isVerticalThrusting = false;
        if (!Jump)
        {
            if (wasJumping)
            {
                stoppedJumpingTime = Time.time;
                wasJumping = false;
            }
            if (availableVerticalThrustTime < 0.6f)
            {
                availableVerticalThrustTime = Mathf.Clamp(availableVerticalThrustTime + Time.fixedDeltaTime * 0.6f, 0f, 0.6f);
            }
            return velocity;
        }
        if (Time.time - stoppedJumpingTime < 0.3f)
        {
            return velocity;
        }
        availableVerticalThrustTime = Mathf.Clamp(availableVerticalThrustTime - Time.fixedDeltaTime, 0f, 0.6f);
        if (availableVerticalThrustTime == 0f)
        {
            stoppedJumpingTime = Time.time;
            wasJumping = false;
            return velocity;
        }
        if (vehicleEnergyContainer.OutOfEnergy)
        {
            return velocity;
        }
        isVerticalThrusting = true;
        if (!wasJumping)
        {
            velocity += Vector3.up * jumpForce;
        }
        wasJumping = true;
        return velocity;
    }

    private float DragCoefficientXZHullRotationFactor(Vector3 velocity, float hullRotationFactor)
    {
        velocity.Normalize();
        return Mathf.Abs(Vector3.Dot(Controller.transform.rotation * Vector3.right, velocity)) * hullRotationFactor;
    }

    public void UpdateConfiguration(Dictionary<object, object> data)
    {
        if (data != null)
        {
            int clampedInt = data.GetClampedInt("speed", 1, speedDragXZMap.Count, 8);
            dragCoefficientXZ = Mathf.Clamp(speedDragXZMap[clampedInt - 1], speedDragXZMap[0], speedDragXZMap[speedDragXZMap.Count - 1]);
            dragCoefficientXZFromInit = dragCoefficientXZ;
            jumpForce = data.GetClampedFloat("jumpHeight", 0f, 20f, jumpForce);
            angularSpeed = data.GetClampedFloat("turningSpeed", 0.5f, 6f, angularSpeed);
        }
    }
}
