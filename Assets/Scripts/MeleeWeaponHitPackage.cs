using System;
using MV.Common;
using MV.WorldObject;
using UnityEngine;

public class MeleeWeaponHitPackage : InteractionPackage
{
    private const PlayerKilledByType killedByType = PlayerKilledByType.MeleeWeapon;

    public MeleeWeaponHitPackage() { }

    public static InteractionData Create(float damage, Vector3 impulse)
    {
        return new InteractionData(InteractionPackageType.MeleeWeaponHit, damage, impulse, PlayerKilledByType.MeleeWeapon);
    }

    public override void ParseAndHandlePackage(MVWorldObjectClient worldObjectClient, MVPlayer shooter, InteractionData interactionStruct)
    {
        HandlePackage(worldObjectClient, shooter, interactionStruct.Damage, PlayerKilledByType.MeleeWeapon, interactionStruct.Impulse, AvatarModifierPackageType.NoFriction);
    }
}
