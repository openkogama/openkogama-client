using System;
using MV.Common;

public class VehicleInteractable : MVInteractable, IMoveHitHandler
{
    public VehicleInteractable() { }

    public override void TakeDamage(float amount, MVPlayer damageDealer, PlayerKilledByType damageType)
    {
        if (!IgnoreDamage(damageDealer))
        {
            float value = health.Value;
            health.Value -= amount;
            if (health.Value <= 0f && !(value > 0f))
            {
            }
        }
    }

    public override void TakeDamageOverTime(AvatarModifierPackageType type, MVPlayer damageDealer, PlayerKilledByType damageType)
    {
        AddModifier(type, damageDealer.ActorNr);
    }

    public override void Heal(float amount, MVPlayer healer)
    {
        if (IgnoreHealing(healer))
        {
            return;
        }
        health.Value += amount;
        if (maxHealth != null && health.Value > (float)maxHealth.Value)
        {
            health.Value = maxHealth.Value;
        }
    }

    public override void HealOverTime(AvatarModifierPackageType type, MVPlayer healer)
    {
        AddModifier(type, healer.ActorNr);
    }

    public override void AddModifier(AvatarModifierPackageType type, int id = -1, AvatarModifierPackage.AvatarModifier[] additionalModifers = null)
    {
        if (type != AvatarModifierPackageType.Poison)
        {
            base.AddModifier(type, id, additionalModifers);
        }
    }

    public void HandleMoveHit(MVControllerColliderHit moveHit)
    {
        AddModifier(moveHit.material.ModifierPackageType);
    }
}
