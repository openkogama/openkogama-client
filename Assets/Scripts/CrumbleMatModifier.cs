using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrumbleMatModifier : AvatarModifier
{
    public ParticleSystem CrumbleParticles;
    private bool isDeactivating;

    public override AvatarModifierPackageType ModifierType => AvatarModifierPackageType.CrumbleMat;

    public CrumbleMatModifier() { }

    private void Awake() { }
    protected override void OnActivated(Avatar target) { }
    protected override void OnDeactivated(Avatar target) { }
    private void OnDisable() { }
    private void Destroy() { }
    private IEnumerator DoFadeAndDestroy() { return default; }
    private void Update() { }
}
