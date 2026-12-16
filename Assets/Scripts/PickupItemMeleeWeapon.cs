using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class PickupItemMeleeWeapon : PickupItemEditable
{
    [SerializeField]
    private MeleeWeaponAnimationEventHandler animationEventHandler;
    private IEnumerator checkHitCoroutine;
    private bool isUnequipped;

    public override AvatarItemType Type { get => default; }
    public override bool FirstPerson { get => default; }
    public override bool GunMode { get => default; }
    public override int MaxAmmo { get => default; }
    public Color TrailColor { get => default; }
    public Color HitEffectColor { get => default; }

    protected new MeleeWeaponConfiguration Configuration
    {
        get
        {
            return (MeleeWeaponConfiguration)base.Configuration;
        }
        set
        {
            base.Configuration = value;
        }
    }

    protected override string FireSoundEffectName { get => default; }
    protected override string HitSoundEffectName { get => default; }
    protected override string AttackAnimationName => "MeleeWeaponSwing";

    protected class MeleeWeaponConfiguration : PickupItemEditable.EditableItemConfiguration
    {
        public Color trailColor;
        public Color hitEffectColor;

        public MeleeWeaponConfiguration() { }
    }

    public PickupItemMeleeWeapon() { }

    protected override void InitializeAudioPlayers() { }
    protected override EditableItemConfiguration GetDefaultConfiguration() { return default; }
    protected override void SetConfiguration(Dictionary<object, object> itemData) { }
    protected override void OnPickupNewEditableItem() { }
    protected override void OnFire(bool isLocal) { }
    private IEnumerator CheckHitCoroutine(bool isLocal) { return default; }
    private void CheckHit(bool isLocal) { }
    private void OnHit(List<VoxelHit> voxelHits, Ray lineOfFire) { }
    private void OnLocalHit(List<VoxelHit> voxelHits) { }
    private void OnLocalHit(VoxelHit voxelHit) { }
    public override void UpdateWithDirection(Vector3 dir) { }
    public override bool IsSameItemData(Dictionary<object, object> itemData) { return default; }

    public override void OnUnequip()
    {
        isUnequipped = true;
        InterruptFire();
    }

    protected override void InterruptFire() { }
}
