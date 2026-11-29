using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PickupItemImpulseGun : PickupItem
{
    public Transform chargeObject;
    public float hitImpulse;
    public float recoilImpulse;
    public float maxRange;
    public float chargingRate;
    public float radius;
    public ImpulseRay impulseRayPrefab;
    public Color hitColor;
    public Color missColor;
    public float shakeFrequency;
    public float shakePower;
    public Vector3 shakeDirection;
    public AnimationCurve chargeCurve;
    public AnimationCurve shakeCurve;
    [SerializeField]
    private Transform modelTransform;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private StreamedAudioClipManual chargeSoundStream;
    [SerializeField]
    private StreamedAudioClipManual releaseSoundStream;
    private float maxVolume;
    private bool isCharging;
    private float chargeBeginTime;

    protected override bool IsAmmoDepleted { get => default; }
    public override AvatarItemType Type { get => default; }
    public override int Quantity { get => default; }
    public override int MaxAmmo { get => default; }
    public override bool HasUnlimitedAmmo { get => default; }
    public override float ChargeState { get => default; }

    public PickupItemImpulseGun() { }

    private void Awake() { }
    private void DoChargingAnimation() { }
    public override void TriggerBegin(int instigatorActorNr) { }
    private void Update() { }
    public override void TriggerEnd() { }
    private void Fire(float impulseMagnitude, float recoilMagnitude) { }
    private List<MVWorldObjectClient> SphereCastAgainstWorldObjects(Ray lineOfFire) { return default; }
    private Vector3 FindRayTarget(Ray lineOfFire) { return default; }
    private Vector3 ComputeImpulseDirection(Ray lineOfFire) { return default; }
}
