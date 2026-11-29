using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NinjaRunModifier : AvatarModifier
{
    public TrailRenderer trailRenderer;
    [SerializeField]
    private float startWidth;
    [SerializeField]
    private float endWidth;
    [SerializeField]
    private float trailHeight;
    [SerializeField]
    private AudioSource soundEffect;
    private Vector3 oldPosition;
    private Vector3 oldScale;
    private float initialVolume;
    private bool isDestroying;
    private Transform ownerTransform;
    private const float minRemoteSpeed = 0.1f;

    public override AvatarModifierPackageType ModifierType { get => default; }

    public NinjaRunModifier() { }

    private void Awake() { }
    protected override void OnActivated(Avatar target) { }
    protected override void OnDeactivated(Avatar target) { }
    private void OnDisable() { }
    private IEnumerator DoFadeAndDestroy() { return default; }
    private void Update() { }
}
