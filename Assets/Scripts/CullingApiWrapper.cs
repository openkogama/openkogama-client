using System;
using System.Collections.Generic;
using UnityEngine;

public static class CullingApiWrapper
{
    public const int dynamicObjectsDistanceBand = 3;
    public const int overrideDynamicObjectsDistanceBand = 2;
    public const int npcDistanceBandOverride = 3;
    public static float baseDistance;
    public static BoundingSphere[] spheres;
    private const int extraSpheres = 1000;
    private static CullingGroup cullingGroup;
    private static Dictionary<int, ICullingSubscriber> cullingSubscribers;
    private static readonly float[] sizes;

    public static int NumBoundSpheres { get; private set; }
    public static Camera TargetCamera { get => default; set { } }

    static CullingApiWrapper() { }

    public static void Init(int initialSphereCount, Camera camera, float newBaseDistance) { }
    public static bool IsVisible(int index) { return default; }
    public static int GetDistance(int index) { return default; }
    public static void SetDistanceReferencePoint(Transform distanceReferencePoint) { }
    public static void Subscribe(ICullingSubscriber iCullingGroupSubscriber) { }
    public static void UnSubscribe(ICullingSubscriber unSubscriber) { }
    public static void DebugVisualize() { }
    public static bool Visible(CullingGroupEvent cullingGroupEvent, int distanceBandIndex) { return default; }
    public static void ChangeDistances(float newBaseDistance, Camera camera) { }
    public static int GetDistanceBand(float radius) { return default; }
    private static float[] UpdateDistances(float newBaseDistance) { return default; }
    public static void Destroy() { }
    public static void PostDestroyCleanup() { }
    public static void DebugCullingEvent(CullingGroupEvent cullingGroupEvent) { }
    private static void AddBoundingSphere() { }
    private static void OnStateChanged(CullingGroupEvent cullingGroupEvent) { }
}
