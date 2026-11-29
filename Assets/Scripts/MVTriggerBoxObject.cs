using System;
using UnityEngine;

public class MVTriggerBoxObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    public GameObject useInteractionRotator;

    public GameObject VisualObject { get => default; }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }

    public MVTriggerBoxObject() { }

    protected override void OnValidate() { }
}
