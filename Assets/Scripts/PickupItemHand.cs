using System;
using MV.Common;

public class PickupItemHand : PickupItemWithDelay
{
    public float pushMagnitude;
    public float pushRadius;

    public override AvatarItemType Type { get => default; }
    public override bool FirstPerson { get => default; }
    public override bool GunMode { get => default; }
    public override bool CanUnequip { get => default; }
    public override bool CanHolster { get => default; }
    public override int MaxAmmo { get => default; }
    public override bool HasUnlimitedAmmo { get => default; }
    public override int Quantity { get => default; }

    public PickupItemHand() { }

    public override bool CanFire() { return default; }
    private void Awake() { }
    protected override void OnFire(bool isLocal) { }
    private void DoRemoveCubes() { }
}
