using System;
using UnityEngine;

public class MVGamePointChestObject : ObjectPrefab
{
    [SerializeField]
    private ObjectParticleEmitterScript particles;
    [SerializeField]
    private GamePointChestModelController modelSelector;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private GameObject visualObject;
    public GameObject useInteractionRotator;

    public ObjectParticleEmitterScript Particles { get => default; }
    public GamePointChestModelController ModelSelector { get => default; }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public AudioSource AudioSource { get => default; }
    public GameObject VisualObject { get => default; }

    public MVGamePointChestObject() { }

    protected override void OnValidate() { }
}
