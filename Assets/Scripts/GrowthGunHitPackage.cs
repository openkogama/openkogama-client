using System;
using MV.WorldObject;

public class GrowthGunHitPackage : InteractionPackage
{
    public GrowthGunHitPackage() { }

    public static InteractionData Create()
    {
        return new InteractionData(InteractionPackageType.GrowthGunHit);
    }

    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct)
    {
        HandlePackage(worldObjectClient, shooter, AvatarModifierPackageType.Enlarged);
    }
}
