using System;
using MV.WorldObject;
using UnityEngine;

public class CenterGunHitPackage : InteractionPackage
{
    public CenterGunHitPackage() { }

    public static InteractionData Create(Vector3 impulse) { return default; }
    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct) { }
}
