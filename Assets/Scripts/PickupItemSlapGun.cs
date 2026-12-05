using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class PickupItemSlapGun : PickupItemWithDelay
{
    [SerializeField]
    private AudioSource audioSource;
    public ParticleSystem hitParticles;
    public float maxRange = 50f;
    public float slapStrength = 500f;
    public ImpulseRay impulseRayPrefab;
    public Color slapColor = new Color(128f, 128f, 128f, 128f);
    private int layerMask;
    private static readonly float damage = SlapGunHitPackage.Create(new Vector3(0f, 0f, 0f)).Damage;

    public override AvatarItemType Type => AvatarItemType.SlapGun;
    public override bool CanUnequip => false;
    public override bool FirstPerson { get => default; }
    public override bool GunMode { get => default; }
    public override int Quantity => 0;
    public override int MaxAmmo { get => default; }
    public override bool HasUnlimitedAmmo { get => default; }
    public override bool CanHolster => false;

    public PickupItemSlapGun() { }
    static PickupItemSlapGun() { }

    private void Awake()
    {
        layerMask = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("Player"));
    }

    protected override void OnFire(bool isLocal) { }

    private Vector3 FindRayTarget(Ray lineOfFire)
    {
        VoxelHit voxelHit;
        return (!CollisionDetection.MVHit(lineOfFire, out voxelHit, maxRange, new HashSet<int>(), 1 << LayerMask.NameToLayer("Default"))) ? lineOfFire.GetPoint(maxRange) : voxelHit.point;
    }

    private Vector3 ComputeImpulseDirection(Ray lineOfFire)
    {
        Vector3 direction = lineOfFire.direction;
        direction.y += 0.2f;
        return direction.normalized;
    }
}
