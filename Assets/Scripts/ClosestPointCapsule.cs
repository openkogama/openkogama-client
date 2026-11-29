using System;
using UnityEngine;

public class ClosestPointCapsule : ClosestPointBase
{
    [SerializeField]
    private CapsuleCollider capsule;

    private Transform Transform { get => default; }
    private Vector3 Position { get => default; }
    private Vector3 Scale { get => default; }

    public ClosestPointCapsule(CapsuleCollider c) { }

    public override Vector3 GetClosestPoint(Vector3 from) { return default; }
    private void OnValidate() { }
}
