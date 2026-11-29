using System;
using UnityEngine;

public class ProtectedTransform
{
    private readonly Transform transform;

    public Vector3 localPosition { get => default; set { } }
    public Vector3 position { get => default; set { } }
    public Quaternion localRotation { get => default; set { } }
    public Quaternion rotation { get => default; set { } }
    public Vector3 localScale { get => default; set { } }

    public ProtectedTransform(Transform transform) { }
}
