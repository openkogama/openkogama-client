using System;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.WorldObject;

public static class MVPhysics
{
    private static ObscuredFloat gravity;
    public static PhysicalProperties airPhysicalProperties;

    public static ObscuredFloat Gravity { get => default; set { } }

    static MVPhysics() { }

    public static void Reset() { }
    public static float CalculateJumpVerticalSpeed(float targetJumpHeight) { return default; }
    public static float CalculateJumpForceFromVerticalVelocity(float velocity) { return default; }
}
