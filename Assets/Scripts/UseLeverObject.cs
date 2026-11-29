using System;
using UnityEngine;

public class UseLeverObject : ObjectPrefab
{
    [SerializeField]
    private Collider leverCollider;
    [SerializeField]
    private Collider editCollider;
    [SerializeField]
    private UseInteractor useInteractor;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private Transform plateButtonTransform;
    [SerializeField]
    private GameObject visualRoot;
    public GameObject useInteractionRotator;

    public Collider LeverCollider { get => default; }
    public Collider EditCollider { get => default; }
    public UseInteractor UseInteractor { get => default; set { } }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public Transform PlateButtonTransform { get => default; }
    public GameObject VisualRoot { get => default; }

    public UseLeverObject() { }

    protected override void OnValidate() { }
}
