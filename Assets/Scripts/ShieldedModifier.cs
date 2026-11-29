using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldedModifier : AvatarModifier
{
    [SerializeField]
    private MeshRenderer shieldRenderer;
    [SerializeField]
    private float targetRimVisibility;
    [SerializeField]
    private float targetAlpha;
    [SerializeField]
    private RotatingShieldLine lineRenderer;
    private Material shieldMat;
    private bool readyToPlayEffect;
    private float prevHealth;

    public override AvatarModifierPackageType ModifierType { get => default; }

    public ShieldedModifier() { }

    public override bool EvaluateShouldBeAdded(Dictionary<AvatarModifierPackageType, AvatarModifier> modifiers) { return default; }
    protected override void OnActivated(Avatar target) { }
    protected override void OnDeactivated(Avatar target) { }
    private void AvatarStateChangedHandler(object state) { }
    private void OnHealthChange(object floatHealth) { }
    private IEnumerator MakeVisible(float fadeInTime, float fadeOutTime) { return default; }
}
