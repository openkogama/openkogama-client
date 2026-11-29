using System;
using MV.WorldObject;

public class MouseGunHitPackage : InteractionPackage
{
    public MouseGunHitPackage() { }

    public static InteractionData Create() { return default; }
    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct) { }
}
