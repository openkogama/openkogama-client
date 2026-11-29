using System;
using MV.WorldObject;

public class RailgunHitPackage : InteractionPackage
{
    public RailgunHitPackage() { }

    public static InteractionData Create() { return default; }
    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct) { }
}
