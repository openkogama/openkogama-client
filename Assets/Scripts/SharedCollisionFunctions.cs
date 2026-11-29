using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public static class SharedCollisionFunctions
{
    private static readonly RaycastHitComparer rayHitComparer;
    private static readonly PhysicsCollisionDatasWrapper physicsCollisionWrapper;

    static SharedCollisionFunctions() { }

    public static PhysicsCollisionDatasWrapper GetPhysicsCollisionData(Collider[] overlapResult, UnityEngine.RaycastHit[] hits, Vector3 origin) { return default; }
    public static PhysicsCollisionDatasWrapper GetPhysicsCollisionData(int overlapAmount, Collider[] overlapResult, int hitAmount, UnityEngine.RaycastHit[] hits, Vector3 origin) { return default; }
    public static void GetVoxelBounds(ref IntVector min, ref IntVector max, Bounds localSpaceBounds) { }
    public static void SetToNoneVoxelHit(ref VoxelHit voxelHit, PhysicsCollisionData hit, int woId) { }
    public static void SetToVoxelHit(ref VoxelHit voxelHit0, ref VoxelHit voxelHit1) { }
    public static bool IgnoreCollision(MVWorldObjectClient wo, HashSet<int> ignoreWoIds) { return default; }
}
