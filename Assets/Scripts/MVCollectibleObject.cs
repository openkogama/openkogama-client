using System;
using UnityEngine;

public class MVCollectibleObject : ObjectPrefab
{
    [SerializeField]
    private StreamedSharedMaterialHandler handler;
    [SerializeField]
    private GreyOutObjectScript pickupItem;
    [SerializeField]
    private GameObject pickupMesh;
    [SerializeField]
    private ObjectParticleEmitterScript particles;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private WorldObjectEnableController worldObjectEnableController;
    [SerializeField]
    private TriggerBoxEvents triggerBoxEvents;
    [SerializeField]
    private AllWorldObjectTriggerBoxEvents allWorldObjectTriggerBoxEvents;
    [SerializeField]
    private CollectibleEffects collectibleEffects;

    public GreyOutObjectScript PickupItem { get => default; }
    public GameObject PickupMesh { get => default; }
    public ObjectParticleEmitterScript Particles { get => default; }
    public AudioSource AudioSource { get => default; }
    public WorldObjectEnableController WorldObjectEnableController { get => default; }
    public TriggerBoxEvents TriggerBoxEvents { get => default; }
    public AllWorldObjectTriggerBoxEvents AllWorldObjectTriggerBoxEvents { get => default; }
    public CollectibleEffects CollectibleEffects { get => default; }

    public MVCollectibleObject() { }

    private void Start() { }
    protected override void OnValidate() { }
}
