using System;
using UnityEngine;

public abstract class AvatarAccessory : MonoBehaviour
{
    private Transform _transform;
    private Collider[] _colliders;
    private Renderer[] _renderers;
    private bool _visible;

    public abstract AccessorySettings AccessorySettings { get; }
    public string AssetPath { get; private set; }
    public float Offset { get; set; }
    public float Scale { get; set; }
    public Transform Transform { get => default; }
    public Collider[] Colliders { get => default; }
    public Renderer[] Renderers { get => default; }
    public bool Visible { get => default; set { } }
    public virtual Vector3 AttachmentPointWorldPos { get => default; }
    public virtual bool HasAttachmentPoint { get => default; }

    protected AvatarAccessory() { }

    protected virtual void Awake() { }
    protected virtual void Start() { }
    protected virtual void Update() { }
    public virtual Bounds GetWorldBounds() { return default; }
    public virtual Bounds GetLocalBounds() { return default; }
    public virtual void InitAccessory(string assetReqPath, string bundleName) { }
}
