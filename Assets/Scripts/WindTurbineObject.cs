using System;
using UnityEngine;

public class WindTurbineObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private Transform areaColliderTransform;
    [SerializeField]
    private Collider areaCollider;
    [SerializeField]
    private Collider editorCollider;
    [SerializeField]
    private ParticleSystem windParticleSystem;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;

    public GameObject VisualObject { get => default; }
    public Transform AreaColliderTransform { get => default; }
    public Collider AreaCollider { get => default; }
    public Collider EditorCollider { get => default; }
    public ParticleSystem WindParticleSystem { get => default; }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }

    public WindTurbineObject() { }
}
