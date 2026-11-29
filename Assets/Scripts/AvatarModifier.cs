using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class AvatarModifier : MonoBehaviour
{
    protected float timeStamp;
    private bool isActivated;
    protected Avatar owner;

    public bool IsActivated { get => default; }
    public bool IsLocal { get => default; }
    public Avatar Owner { get => default; }
    public abstract AvatarModifierPackageType ModifierType { get; }

    protected AvatarModifier() { }

    public static AvatarModifier CreateFromType(AvatarModifierPackageType type, Avatar owner) { return default; }
    public virtual bool EvaluateShouldBeAdded(Dictionary<AvatarModifierPackageType, AvatarModifier> modifiers) { return default; }
    public virtual void ResetTimeStamp() { }
    public void Activate(Avatar target) { }
    public void Deactivate(Avatar target) { }
    protected virtual void OnActivated(Avatar target) { }
    protected virtual void OnDeactivated(Avatar target) { }
}
