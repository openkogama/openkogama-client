using System;
using UnityEngine;

public class MVGameCoinObject : ObjectPrefab
{
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private GreyOutObjectScript pickupItem;
    [SerializeField]
    private ObjectParticleEmitterScript particles;
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private RotateLocal rotateLocal;
    public GameObject useInteractionRotator;

    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public AudioSource AudioSource { get => default; }
    public GreyOutObjectScript PickupItem { get => default; }
    public ObjectParticleEmitterScript Particles { get => default; }
    public RotateLocal RotateLocal { get => default; }
    public GameObject VisualObject { get => default; }

    public MVGameCoinObject() { }

    protected override void OnValidate() { }
}
