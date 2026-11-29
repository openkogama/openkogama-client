using System;
using UnityEngine;

public class AvatarAccessoryParticles : AvatarAccessory
{
    private Vector3 prevPosition;
    private AccessoryParticlesSettings accessoryParticlesSettings;
    private ParticleSystem rootParticleSystem;

    public AccessoryParticlesSettings AccessoryParticlesSettings { get => default; }
    public ParticleSystem RootParticleSystem { get => default; }
    public override AccessorySettings AccessorySettings { get => default; }

    public AvatarAccessoryParticles() { }

    public override Bounds GetWorldBounds() { return default; }
    public override Bounds GetLocalBounds() { return default; }
    protected override void Update() { }
}
