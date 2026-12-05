using System;
using MV.WorldObject;

public class HealRayHitPackage : InteractionPackage
{
    public HealRayHitPackage() { }

    public static InteractionData Create()
    {
        return new InteractionData(InteractionPackageType.HealRayHit);
    }

    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct)
    {
        HandlePackage(worldObjectClient, shooter, AvatarModifierPackageType.RayHeal);
    }
}
