using System;
using System.Collections;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using MV.Common;
using UnityEngine;

public class PickupItemFlamethrower : PickupItem
{
    [SerializeField]
    private ParticleSystem flameParticles;
    [SerializeField]
    private float hitRadius;
    [SerializeField]
    [Tooltip("How many seconds a fueltank lasts.")]
    private ObscuredFloat maxFuelTime;
    [SerializeField]
    private float maxRange;
    [SerializeField]
    private float flamerMinimumBurnTime;
    [SerializeField]
    private AudioSource audioSource;
    private float flamerStartTime;
    private bool isFlaming;
    private ObscuredFloat currentFuel;

    public override AvatarItemType Type { get => default; }
    public override int Quantity { get => default; }
    public override int MaxAmmo { get => default; }
    public override bool HasPercentageAmmo { get => default; }

    public PickupItemFlamethrower() { }

    private bool IsStillFlaming() { return default; }
    private void Awake() { }
    private void Update() { }
    public override void ResetAmmo() { }
    private IEnumerator DoFlaming() { return default; }
    private IEnumerator DoFuelBurn() { return default; }
    public override void TriggerBegin(int instigatorActorNr) { }
    public override void TriggerEnd() { }
}
