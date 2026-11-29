using System;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.Common;
using UnityEngine;

public class PickupItemSixShooter : PickupItemWithDelay
{
    [SerializeField]
    private ObscuredInt maxAmmo;
    [SerializeField]
    private float recoilImpact;
    [SerializeField]
    private float bulletRange;
    [SerializeField]
    private float bulletSpeed;
    [SerializeField]
    private float hitImpact;
    [SerializeField]
    private AudioSource fireSound;
    [SerializeField]
    private ParticleSystem muzzleParticles;
    public Animation animComponent;
    private ObscuredInt currentAmmo;
    private static readonly float baseDamage;

    public override AvatarItemType Type { get => default; }
    public override int Quantity { get => default; }
    public override int MaxAmmo { get => default; }
    protected override bool IsAmmoDepleted { get => default; }

    public PickupItemSixShooter() { }
    static PickupItemSixShooter() { }

    public void Awake() { }
    public override void ResetAmmo() { }
    protected override void OnFire(bool isLocal) { }
    private void OnBulletHit(VoxelHit voxelHit, Ray lineOfFire) { }
    private void OnLocalBulletHit(VoxelHit voxelHit, Ray lineOfFire) { }
}
