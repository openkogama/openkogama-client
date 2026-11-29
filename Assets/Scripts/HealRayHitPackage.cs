using System;
using MV.WorldObject;

public class HealRayHitPackage : InteractionPackage
{
    public HealRayHitPackage() { }

    public static InteractionData Create() { return default; }
    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct) { }
}
