using System;
using MV.Common;
using MV.WorldObject;

public class PickupItemGrowthGun : SizeGunBase
{
    public override AvatarItemType Type => AvatarItemType.GrowthGun;

    public PickupItemGrowthGun() { }

    protected override InteractionData GetPackageData()
    {
        return GrowthGunHitPackage.Create();
    }
}
