using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class PhysicsCollisionDatasWrapper
{
    private int length;
    private readonly List<PhysicsCollisionData> physicsCollisionDatas;

    public int Length { get => default; }
    public PhysicsCollisionData this[int key] { get => default; }

    public PhysicsCollisionDatasWrapper() { }

    public void Clear() { }
    public void Add(UnityEngine.RaycastHit hit) { }
    public void Add(Collider collider, Vector3 origin) { }
}
