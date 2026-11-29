using System;
using System.Collections.Generic;

public class AvatarModifierPackages
{
    public OnModifierExpiredDelegate OnModifierExpired;
    private readonly List<AvatarModifierPackage> packages;

    private bool InPause { get; set; }

    public event EventHandler<EventArgs> OnUnequipItemEvent;
    public event EventHandler<EventArgs> OnDisableVehiclesEvent;

    public delegate void OnModifierExpiredDelegate(AvatarModifierPackage modifier);

    public AvatarModifierPackages() { }

    private void OnResume() { }
    private void OnPause() { }
    public void Update() { }
    public void ClearModifiers() { }
    public void ClearNonPersistantModifiers() { }
    public bool HasModifier(AvatarModifierPackageType type) { return default; }
    private void AddModifierPackage(AvatarModifierPackage modifierPackage, int id) { }
    public void AddModifier(AvatarModifierPackageType modifierPackageType, int id = -1, AvatarModifierPackage.AvatarModifier[] additionalModifers = null) { }
    public ModifierActions GetActionToTakeWithPackageType(AvatarModifierPackageType modifierPackageType) { return default; }
    private bool HandleNewAvatarModifierPackage(AvatarModifierPackage newAvatarModifierPackage) { return default; }
    public AvatarModifierPackageType GetPackageToActWith(AvatarModifierPackageType modifierPackageType, ModifierActions action) { return default; }
    private void RemoveModifierPackage(AvatarModifierPackage modifierPackage, int id) { }
    public void RemoveModifier(AvatarModifierPackageType modifierPackageType, int id = -1) { }
    public float HandleModifierEffect(AvatarModifierEffect modifierEffect, float baseValue) { return default; }
    public bool HasModifierEffect(AvatarModifierEffect modifierEffect) { return default; }
    public Dictionary<int, float> ComputeModifierEffectGroupedById(AvatarModifierEffect modifierEffect, float baseValue) { return default; }
}
