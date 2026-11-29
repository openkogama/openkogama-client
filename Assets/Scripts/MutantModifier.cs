using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MutantModifier : AvatarModifier
{
    public ParticleSystem fireParticles;
    private bool isDeactivating;
    private int layerMask;

    public override AvatarModifierPackageType ModifierType { get => default; }

    public MutantModifier() { }

    private void Awake() { }
    protected override void OnActivated(Avatar target) { }
    protected override void OnDeactivated(Avatar target) { }
    private void OnDisable() { }
    private IEnumerator DoFadeAndDestroy() { return default; }
    private void Update() { }
}
