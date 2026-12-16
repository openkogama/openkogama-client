using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LethalModifier : AvatarModifier
{
    public ParticleSystem lethalParticles;
    private bool isDeactivating;

    public override AvatarModifierPackageType ModifierType => AvatarModifierPackageType.Lethal;

    public LethalModifier() { }

    protected override void OnActivated(Avatar target) { }
    protected override void OnDeactivated(Avatar target) { }
    private void OnDisable() { }
    private IEnumerator DoFadeAndDestroy() { return default; }
    private void Destroy() { }
}
