using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealingMatModifier : AvatarModifier
{
    public ParticleSystem healingParticles;
    private bool isDeactivating;

    public override AvatarModifierPackageType ModifierType => AvatarModifierPackageType.HealingMat;

    public HealingMatModifier() { }

    protected override void OnActivated(Avatar target) { }
    protected override void OnDeactivated(Avatar target) { }
    private void OnDisable() { }
    private IEnumerator DoFadeAndDestroy() { return default; }
    private void Destroy() { }
}
