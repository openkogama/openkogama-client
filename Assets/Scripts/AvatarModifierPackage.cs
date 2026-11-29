using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;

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
    public static string[] AvatarModifierPackageTypeLookupTable;

    public AvatarModifierPackageType AvatarModifierPackageType { get => default; }
    public AvatarModifierPackageAdditionPolicy AvatarModifierPackageAdditionPolicy { get => default; }
    public bool IsExpired { get => default; set { } }

    public struct AvatarModifier
    {
        public AvatarModifierType avatarModifierType;
        public AvatarModifierEffect avatarModifierEffect;
        public Func<float> value;

        public AvatarModifier(AvatarModifierType avatarModifierType, AvatarModifierEffect avatarModifierEffect, Func<float> value) : this() { }
    }

    public AvatarModifierPackage(AvatarModifierPackageType avatarModifierPackageType, AvatarModifierPackageAdditionPolicy avatarModifierPackageAdditionPolicy, float duration, AvatarModifier[] avatarModifiers, Dictionary<AvatarModifierPackageType, ModifierActions> actionsToTakeVsTypes = null, bool persist = false) : this() { }
    static AvatarModifierPackage() { }

    public bool IsEqualTo(AvatarModifierPackage other) { return default; }
    public void InPause() { }
    public void Renew() { }
}
