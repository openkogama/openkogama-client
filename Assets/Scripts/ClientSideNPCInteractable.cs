using System;
using System.Collections.Generic;
using MV.Common;

public class ClientSideNPCInteractable : MVInteractableBase
{
    private static readonly Dictionary<AvatarModifierPackageType, float> allowedModifiersDictionary;
    private Action<float, MVPlayer, PlayerKilledByType> takeDamageCallback;
    private Action<float, MVPlayer> healCallback;
    private int respawnInterval;
    private float maxHealth;

    public ClientSideNPCInteractable() { }
    static ClientSideNPCInteractable() { }

    public void Init(Action<float, MVPlayer, PlayerKilledByType> takeDamageCallback, Action<float, MVPlayer> healCallback) { }
    public bool IsDead() { return default; }
    public override void TakeDamage(float amount, MVPlayer damageDealer, PlayerKilledByType damageType) { }
    public override void TakeDamageOverTime(AvatarModifierPackageType type, MVPlayer damageDealer, PlayerKilledByType damageType) { }
    public override void Heal(float amount, MVPlayer healer) { }
    public override void HealOverTime(AvatarModifierPackageType type, MVPlayer healer) { }
    public void Reset() { }
    public override void AddModifier(AvatarModifierPackageType type, int id, AvatarModifierPackage.AvatarModifier[] additionalModifers = null) { }
    public override bool HasModifier(AvatarModifierPackageType type) { return default; }
    public override void RemoveModifier(AvatarModifierPackageType type, int id) { }
    public override bool HasModifierEffect(AvatarModifierEffect type) { return default; }
    public override float HandleModifierEffect(AvatarModifierEffect avatarModifierEffect, float baseValue) { return default; }
    public override void ClearModifiers() { }
}
