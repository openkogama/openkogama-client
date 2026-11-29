using System;
using UnityEngine;

public class MVPickupItemBaseObject : ObjectPrefab
{
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private GreyOutObjectScript pickupItem;
    public GameObject useInteractionRotator;

    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public AudioSource AudioSource { get => default; }
    public GreyOutObjectScript PickupItem { get => default; }

    public MVPickupItemBaseObject() { }

    protected override void OnValidate() { }
}
