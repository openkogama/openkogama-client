using System;
using UnityEngine;

public class MVTriggerBoxObject : ObjectPrefab
{
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    public GameObject useInteractionRotator;

    public GameObject VisualObject => visualObject;
    public TriggerBoxEvents TriggerBoxEvents => triggerBoxEvents;

    public MVTriggerBoxObject() { }

    protected override void OnValidate()
    {
    }
}
