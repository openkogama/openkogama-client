using System;
using UnityEngine;

public class MVTeleporterObject : ObjectPrefab
{
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private ParticleSystem objParticleSystem;
    [SerializeField]
    private TeleporterTintObject tintObject;
    public GameObject visualRoot;
    public GameObject useInteractionRotator;

    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public ParticleSystem ParticleSystem { get => default; }
    public TeleporterTintObject TintObject { get => default; }

    public MVTeleporterObject() { }

    protected override void OnValidate() { }
}
