using System;
using UnityEngine;

public class JoystickLockAxis
{
    private Vector2 prevPos;
    private SmoothTouchAxis smoothTouchAxis = new SmoothTouchAxis(3);
    private const float minDotForSupress = 0.8f;
    private const float movementRangeFactor = 0.9f;

    public JoystickLockAxis() { }

    public void Reset(Vector2 startPos)
    {
        smoothTouchAxis.Reset();
        prevPos = startPos;
    }

    public Joystick.SupressAxisFlag UpdateLockToAxis(Vector3 position, float normalizedDistance)
    {
        Vector2 vector = position;
        Vector2 movement = smoothTouchAxis.UpdateSmoothVelocity(prevPos - vector);
        prevPos = vector;
        return SetLockToAxis(movement, normalizedDistance);
    }

    private Joystick.SupressAxisFlag SetLockToAxis(Vector2 movement, float normalizedDistance)
    {
        if (normalizedDistance > movementRangeFactor)
        {
            return Joystick.SupressAxisFlag.None;
        }
        Vector2 normalized = movement.normalized;
        Joystick.SupressAxisFlag supressAxisFlag = Joystick.SupressAxisFlag.None;
        if (Mathf.Abs(Vector2.Dot(Vector2.right, normalized)) > minDotForSupress)
        {
            supressAxisFlag |= Joystick.SupressAxisFlag.Horizontal;
        }
        if (Mathf.Abs(Vector2.Dot(Vector2.up, normalized)) > minDotForSupress)
        {
            supressAxisFlag |= Joystick.SupressAxisFlag.Vertical;
        }
        return supressAxisFlag;
    }
}
