using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;

public class ImpulseHitPackage : InteractionPackage
{
    private readonly Dictionary<int, float> lastShotTime = new Dictionary<int, float>();
    private const float MinImpulseEffect = 0.5f;
    private const float MaxImpulseMagnitude = 3000f;

    public ImpulseHitPackage() { }

    public static InteractionData Create(Vector3 impulse)
    {
        return new InteractionData(InteractionPackageType.ImpulseGunHit, impulse);
    }

    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct)
    {
        HandlePackage(worldObjectClient, shooter, interactionStruct.Impulse, AvatarModifierPackageType.NoFriction);
    }
}
