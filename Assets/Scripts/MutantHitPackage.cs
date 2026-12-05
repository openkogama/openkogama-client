using System;
using MV.Common;
using MV.WorldObject;

public class MutantHitPackage : InteractionPackage
{
    public MutantHitPackage() { }

    public static InteractionData Create()
    {
        return new InteractionData(InteractionPackageType.MutantHit);
    }

    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct)
    {
        HandlePackage(worldObjectClient, shooter, interactionStruct.Damage, PlayerKilledByType.Mutant);
    }
}
