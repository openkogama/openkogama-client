using System;
using UnityEngine;

public class MVCheckpointObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private Animation objAnimation;
    public GameObject useInteractionRotator;

    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public Animation Animation { get => default; }
    public GameObject VisualObject { get => default; }

    public MVCheckpointObject() { }

    protected override void OnValidate() { }
}
