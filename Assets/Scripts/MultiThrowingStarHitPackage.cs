using System;
using MV.WorldObject;

public class MultiThrowingStarHitPackage : InteractionPackage
{
    public MultiThrowingStarHitPackage() { }

    public static InteractionData Create() { return default; }
    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct) { }
}
