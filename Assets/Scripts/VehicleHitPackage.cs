using System;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

public class VehicleHitPackage : InteractionPackage
{
    public VehicleHitPackage() { }

    public static InteractionData Create(Vector3 impulse)
    {
        return new InteractionData(InteractionPackageType.VehicleHit, 0f, impulse, PlayerKilledByType.None);
    }

    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct)
    {
        HandlePackage(worldObjectClient, shooter, interactionStruct.Impulse, AvatarModifierPackageType.NoFriction);
    }
}
