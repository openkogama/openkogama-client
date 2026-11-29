using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrozenModifier : AvatarModifier
{
    public ParticleSystem fireParticles;
    private bool isDeactivating;

    public override AvatarModifierPackageType ModifierType { get => default; }

    public FrozenModifier() { }

    protected override void OnActivated(Avatar target) { }
    protected override void OnDeactivated(Avatar target) { }
    private void OnDisable() { }
    private IEnumerator DoFadeAndDestroy() { return default; }
}
