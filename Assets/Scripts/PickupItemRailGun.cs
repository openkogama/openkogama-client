using System;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.Common;
using UnityEngine;

public class PickupItemRailGun : PickupItemWithDelay
{
    public ParticleSystem chargeParticles;
    [SerializeField]
    private float range;
    [SerializeField]
    private ObscuredInt maxAmmo;
    [SerializeField]
    private RailRay railGunRayPrefab;
    [SerializeField]
    private float targetFieldOfView;
    [SerializeField]
    private ObscuredFloat baseDamage;
    [SerializeField]
    private Color hitColor;
    [SerializeField]
    private Color missColor;
    [SerializeField]
    private AudioSource releaseSound;
    [SerializeField]
    private AudioSource chargeAudioSource;
    [SerializeField]
    private AnimationCurve chargeCurve;
    [SerializeField]
    private float curveChargeLength;
    private float toFieldOfView;
    private float initialFOV;
    private bool canDoFOVZoom;
    private bool isCharging;
    private float chargeBeginTime;
    private ObscuredInt currentAmmo;
    private float currentCharge;
    private int hitLayerMask;

    public override AvatarItemType Type { get => default; }
    protected override bool IsAmmoDepleted { get => default; }
    public override int Quantity { get => default; }
    public override int MaxAmmo { get => default; }
    public override float ChargeState { get => default; }
    public override Color CrossHairColor { get => default; }

    public PickupItemRailGun() { }

    private void Awake() { }
    public override void ResetAmmo() { }
    public override void OnLeaveVehicleWithWeapon() { }
    public override void OnEnterVehicleWithWeapon() { }
    private void DoChargingAnimation() { }
    private void Update() { }
    public override void OnEquip() { }
    public override void OnUnequip() { }
    public override void TriggerBegin(int instigatorActorNr) { }
    public override void TriggerEnd() { }
    private new void Fire() { }
}
