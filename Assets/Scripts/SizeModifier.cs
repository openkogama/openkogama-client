using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SizeModifier : AvatarModifier
{
    [SerializeField]
    protected float timeToSize;
    [SerializeField]
    protected float sizeModifier;
    [SerializeField]
    protected float sizeUnstableAfterSeconds;
    [SerializeField]
    protected float unstableSpeed;
    [SerializeField]
    protected float sineStrength;
    [SerializeField]
    protected AudioSource audioSource;
    [SerializeField]
    protected StreamedAudioClipManual growSoundStream;
    [SerializeField]
    protected StreamedAudioClipManual shrinkSoundStream;
    protected Vector3 defaultScale;
    protected bool isDeactivating;

    protected delegate void ActionDelegate(float time);

    protected SizeModifier() { }

    protected override void OnActivated(Avatar target) { }
    public override void ResetTimeStamp() { }
    protected override void OnDeactivated(Avatar target) { }
    protected virtual void UnScale() { }
    protected virtual void Scale() { }
    protected float BlockStep(float t, float steps, float clampMin, float clampMax) { return default; }
    protected IEnumerator DoForSeconds(float duration, ActionDelegate body) { return default; }
    protected void Unstablize() { }
}
