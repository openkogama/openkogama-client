using System;
using UnityEngine;

public class AndroidFirstPersonCamera : FirstPersonCamera
{
    [SerializeField]
    private AxisBias axisBias;
    [SerializeField]
    private InputMovementPrecisionModifier inputMovementPrecisionModifier;

    public AndroidFirstPersonCamera() { }

    protected override void UpdateCameraRotation()
    {
        if (!MVGameControllerBase.WebPlayAsTouch || !InputActive)
        {
            return;
        }
        Vector3 input = new Vector3(MVInputWrapper.GetAxisWithoutSensitivity("Mouse Y"), MVInputWrapper.GetAxisWithoutSensitivity("Mouse X"), 0f);
        input = inputMovementPrecisionModifier.GetPrecisionInput(input);
        input.z = 0f;
        input = axisBias.GetBiasedVector(input);
        targetRotation.x += input.x * pitchSensitivity;
        targetRotation.y += input.y * yawSensitivity;
        targetRotation.x = EulerClamp(targetRotation.x, -maxLookAngleDownward, maxLookAngleUpward);
        smoothRotation.SetTargetRotation(targetRotation);
        transform.rotation = smoothRotation.GetLerpRotation(transform.rotation);
    }

    private float DegreesBetween(float eulerA, float eulerB)
    {
        eulerA = Mathf.Repeat(eulerA, 360f);
        eulerB = Mathf.Repeat(eulerB, 360f);
        float num = Mathf.Abs(eulerA - eulerB);
        return (!(num > 180f)) ? num : (360f - num);
    }

    private float EulerClamp(float a, float min, float max)
    {
        a = Mathf.Repeat(a, 360f);
        min = Mathf.Repeat(min, 360f);
        max = Mathf.Repeat(max, 360f);
        if (a >= min || a <= max)
        {
            return a;
        }
        return (!(DegreesBetween(a, min) < DegreesBetween(a, max))) ? max : min;
    }
}
