using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public struct AvatarModifierPackage
{
    public int id;
    public ObscuredFloat duration;
    public AvatarModifier[] avatarModifiers;
    public Dictionary<AvatarModifierPackageType, ModifierActions> actionsToTakeVsTypes;
    private ObscuredFloat timeStamp;
    public bool persistant;
    private float lastTimeStamp;
    private AvatarModifierPackageType avatarModifierPackageType;
    private AvatarModifierPackageAdditionPolicy avatarModifierPackageAdditionPolicy;
    public static string[] AvatarModifierPackageTypeLookupTable = new string[26]
    {
        "_None", "_Fire", "_Mutant", "_Sticky", "_Poison", "_WallJump", "_InstantDeath", "_NoFriction", "_FlamerBurn", "_Underwater",
        "_Frozen", "_NinjaRun", "_Shrunken", "_WindFriction", "_DisableVehiclePickup", "_Enlarged", "_Shielded", "_SpawnProtection", "_RayHeal", "_TimeAttackFlagDebriefSlow",
        "_Lethal", "_HealingMat", "_SlowMat", "_SpeedMat", "_CrumbleMat", "_RayHealEnemy"
    };

    public AvatarModifierPackageType AvatarModifierPackageType => avatarModifierPackageType;
    public AvatarModifierPackageAdditionPolicy AvatarModifierPackageAdditionPolicy => avatarModifierPackageAdditionPolicy;

    public bool IsExpired
    {
        get
        {
            if ((float)duration > Time.time - (float)timeStamp)
            {
                return false;
            }
            return true;
        }
        set
        {
            if (value)
            {
                timeStamp = (0f - (float)duration) * 2f;
            }
        }
    }

    public struct AvatarModifier
    {
        public AvatarModifierType avatarModifierType;
        public AvatarModifierEffect avatarModifierEffect;
        public Func<float> value;

        public AvatarModifier(AvatarModifierType avatarModifierType, AvatarModifierEffect avatarModifierEffect, Func<float> value)
        {
            this.avatarModifierType = avatarModifierType;
            this.avatarModifierEffect = avatarModifierEffect;
            this.value = value;
        }
    }

    public AvatarModifierPackage(AvatarModifierPackageType avatarModifierPackageType, AvatarModifierPackageAdditionPolicy avatarModifierPackageAdditionPolicy, float duration, AvatarModifier[] avatarModifiers, Dictionary<AvatarModifierPackageType, ModifierActions> actionsToTakeVsTypes = null, bool persist = false)
    {
        persistant = persist;
        id = -1;
        this.avatarModifierPackageType = avatarModifierPackageType;
        this.avatarModifierPackageAdditionPolicy = avatarModifierPackageAdditionPolicy;
        this.duration = duration;
        this.avatarModifiers = avatarModifiers;
        timeStamp = Time.time;
        lastTimeStamp = timeStamp;
        this.actionsToTakeVsTypes = actionsToTakeVsTypes;
    }
    static AvatarModifierPackage() { }

    public bool IsEqualTo(AvatarModifierPackage other)
    {
        return other.AvatarModifierPackageType == AvatarModifierPackageType && other.id == id;
    }

    public void InPause()
    {
        float time = Time.time;
        timeStamp = (float)timeStamp + (time - lastTimeStamp);
        lastTimeStamp = time;
    }

    public void Renew()
    {
        timeStamp = Time.time;
    }
}
