using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public abstract class PickupItemWithDelay : PickupItem, IUpdatecontrollerSubscriberUpdate
{
    public Color crossHairCannotFireLow;
    public Color crossHairCannotFireHigh;
    public Color crossHairCanFire;
    [SerializeField]
    protected ObscuredFloat fireInterval;
    protected bool isFiring;
    protected float lastFireTime;
    private bool triggerBegin;

    protected override bool IsAmmoDepleted { get => default; }
    protected bool IsOnCooldown { get => default; }
    public override Color CrossHairColor { get => default; }

    protected PickupItemWithDelay() { }

    protected virtual void OnFire(bool isLocal) { }
    public override void TriggerBegin(int instigatorActorNr) { }
    public override void TriggerEnd() { }
    public override void OnEquip() { }
    private void Fire() { }
    protected virtual void OnDestroy() { }
    public virtual void UpdateControllerUpdate() { }
    public void UpdateControllerFixedUpdate() { }
}
