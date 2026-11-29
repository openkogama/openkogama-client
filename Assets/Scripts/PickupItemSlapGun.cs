using System;
using MV.Common;
using UnityEngine;

public class PickupItemSlapGun : PickupItemWithDelay
{
    [SerializeField]
    private AudioSource audioSource;
    public ParticleSystem hitParticles;
    public float maxRange;
    public float slapStrength;
    public ImpulseRay impulseRayPrefab;
    public Color slapColor;
    private int layerMask;
    private static readonly float damage;

    public override AvatarItemType Type { get => default; }
    public override bool CanUnequip { get => default; }
    public override bool FirstPerson { get => default; }
    public override bool GunMode { get => default; }
    public override int Quantity { get => default; }
    public override int MaxAmmo { get => default; }
    public override bool HasUnlimitedAmmo { get => default; }
    public override bool CanHolster { get => default; }

    public PickupItemSlapGun() { }
    static PickupItemSlapGun() { }

    private void Awake() { }
    protected override void OnFire(bool isLocal) { }
    private Vector3 FindRayTarget(Ray lineOfFire) { return default; }
    private Vector3 ComputeImpulseDirection(Ray lineOfFire) { return default; }
}
