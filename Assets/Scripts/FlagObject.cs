using System;
using UnityEngine;

public class FlagObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private TintObject tintObject;
    public GameObject useInteractionRotator;

    public GameObject VisualObject { get => default; }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public TintObject TintObject { get => default; }

    public FlagObject() { }

    protected override void OnValidate() { }
}
