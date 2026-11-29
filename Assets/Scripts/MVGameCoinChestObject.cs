using System;
using UnityEngine;

public class MVGameCoinChestObject : ObjectPrefab
{
    [SerializeField]
    private ObjectParticleEmitterScript particles;
    [SerializeField]
    private GameCoinChestModelSelector modelSelector;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private GameObject visualObject;
    public GameObject useInteractionRotator;

    public ObjectParticleEmitterScript Particles { get => default; }
    public GameCoinChestModelSelector ModelSelector { get => default; }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public AudioSource AudioSource { get => default; }
    public GameObject VisualObject { get => default; }

    public MVGameCoinChestObject() { }

    protected override void OnValidate() { }
}
