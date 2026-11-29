using System;
using MV.Common;
using MV.WorldObject;

public class PickupItemMouseGun : SizeGunBase
{
    public override AvatarItemType Type { get => default; }

    public PickupItemMouseGun() { }

    protected override InteractionData GetPackageData() { return default; }
}
