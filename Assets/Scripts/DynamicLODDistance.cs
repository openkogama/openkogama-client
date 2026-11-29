using System;

public class DynamicLODDistance
{
    private float volumePercentChangePrSecond;
    private int prevTick;
    private float currentRadius;
    private readonly float maxVolume;
    public readonly float minRadius;
    public readonly float maxRadius;
    public readonly int maxNumObjects;

    public float CurrentRadius { get => default; }

    public DynamicLODDistance(float minRadius, float maxRadius, int maxNumObjects) { }

    public void Update(int numObjects) { }
    public float GetDeltaTime() { return default; }
    private static float RadiusToVolume(float radius) { return default; }
    private static float VolumeToRadius(float volume) { return default; }
    private float GetTargetVolume(float numObjectsMaxObjectsRatio) { return default; }
    public static void Test() { }
    private static void TickTest() { }
    private static void UpdateTest() { }
    private static void MathTest() { }
}
