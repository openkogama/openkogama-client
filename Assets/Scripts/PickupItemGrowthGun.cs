using System;
using MV.Common;
using MV.WorldObject;

public class PickupItemGrowthGun : SizeGunBase
{
    public override AvatarItemType Type { get => default; }

    public PickupItemGrowthGun() { }

    protected override InteractionData GetPackageData() { return default; }
}
