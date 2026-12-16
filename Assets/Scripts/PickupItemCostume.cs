using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class PickupItemCostume : PickupItemEditable
{
    [SerializeField]
    private TrailRenderer trailRenderer;
    private BoxCollider costumeTriggerCollider;

    public override AvatarItemType Type { get => default; }
    public override bool FirstPerson { get => default; }
    public override bool GunMode { get => default; }
    public override bool CanHolster { get => default; }
    public override int MaxAmmo { get => default; }
    public Color TrailColor { get => default; }

    protected new CostumeConfiguration Configuration
    {
        get
        {
            return (CostumeConfiguration)base.Configuration;
        }
        set
        {
            base.Configuration = value;
        }
    }

    protected class CostumeConfiguration : PickupItemEditable.EditableItemConfiguration
    {
        public float health;
        public float movementSpeed;
        public float trailLength;
        public bool isPlayerInvisible;
        public bool playersCanCollide;
        public bool isTrailEnabled;
        public Color trailColor;

        public CostumeConfiguration() { }
    }

    public PickupItemCostume() { }

    protected override void Initialize() { }
    protected override EditableItemConfiguration GetDefaultConfiguration() { return default; }
    protected override void SetConfiguration(Dictionary<object, object> itemData) { }
    protected override void OnPickupNewEditableItem() { }
    public override void OnStateChanged(Dictionary<object, object> newState) { }
    private void OnHealthStateChanged() { }
    private void OnSpeedStateChanged() { }
    private void OnArcTrailStateChanged() { }
    private void OnCollisionStateChanged() { }
    private void OnAvatarInvisibleStateChanged() { }
    private void SetAvatarInvisibility(bool isInvisible, MVAvatar avatar) { }
    private void OnLocalPlayerTeamChanged() { }
    private void CalculateRemoteAvatarUIVisibility(bool isInvisible, MVAvatarRemote avatar) { }

    protected override void OnFire(bool isLocal)
    {
        isFiring = false;
    }

    public override void UpdateWithDirection(Vector3 dir) { }
    public override bool IsSameItemData(Dictionary<object, object> itemData) { return default; }
    protected override void InterruptFire() { }
    public override void OnEnterVehicleWithWeapon() { }
    protected override void OnDestroy() { }
    protected override void InitializeAudioPlayers() { }
}
