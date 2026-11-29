using System;
using MV.WorldObject;

public class FlamethrowerHitPackage : InteractionPackage
{
    public FlamethrowerHitPackage() { }

    public static InteractionData Create() { return default; }
    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct) { }
}
