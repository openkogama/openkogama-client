using System;
using UnityEngine;

public class FireObject : ObjectPrefab
{
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private ParticleSystem fireParticleSystem;
    [SerializeField]
    private GameObject visualObject;
    [SerializeField]
    private Collider fireCollider;
    [SerializeField]
    private AnimationCurve soundIntensityScale;
    public Action OnFireObjectCreated;

    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public ParticleSystem ParticleSystem { get => default; }
    public AudioSource AudioSource { get => default; }
    public Collider FireCollider { get => default; }
    public GameObject VisualObject { get => default; }
    public AnimationCurve SoundIntensityScale { get => default; }

    public FireObject() { }

    private void OnEnable() { }
}
