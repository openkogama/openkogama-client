using System;
using UnityEngine;

public class ShootableButtonObject : ObjectPrefab
{
    [SerializeField]
    private Collider editCollider;
    [SerializeField]
    private GreyOutObjectScript greyOutObject;
    [SerializeField]
    private Collider targetCollider2D;
    [SerializeField]
    private Collider targetCollider3D;
    [SerializeField]
    private GameObject visualRoot;

    public Collider EditCollider { get => default; }
    public Collider TargetCollider2D { get => default; }
    public Collider TargetCollider3D { get => default; }
    public GreyOutObjectScript GreyOutObject { get => default; }
    public GameObject VisualRoot { get => default; }

    public ShootableButtonObject() { }

    protected override void OnValidate() { }
}
