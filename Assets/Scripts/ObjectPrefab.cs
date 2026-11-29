using System;
using UnityEngine;

public class ObjectPrefab : MonoBehaviour
{
    [SerializeField]
    protected Renderer[] meshRenderers;
    [SerializeField]
    protected Collider mainCollider;

    public Renderer[] MeshRenderers { get => default; }
    public Collider Collider { get => default; }

    public ObjectPrefab() { }

    protected virtual void OnValidate() { }
}
