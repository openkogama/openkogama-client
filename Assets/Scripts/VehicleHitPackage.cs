using System;
using MV.WorldObject;
using UnityEngine;

public class VehicleHitPackage : InteractionPackage
{
    public VehicleHitPackage() { }

    public static InteractionData Create(Vector3 impulse) { return default; }
    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct) { }
}
