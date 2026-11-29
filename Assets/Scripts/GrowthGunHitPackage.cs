using System;
using MV.WorldObject;

public class GrowthGunHitPackage : InteractionPackage
{
    public GrowthGunHitPackage() { }

    public static InteractionData Create() { return default; }
    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct) { }
}
