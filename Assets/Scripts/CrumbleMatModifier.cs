using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class CrumbleMatModifier : AvatarModifier
{
    public ParticleSystem CrumbleParticles;
    private bool isDeactivating;

    public override AvatarModifierPackageType ModifierType => AvatarModifierPackageType.CrumbleMat;

    public CrumbleMatModifier() { }

    private void Awake() { }
    protected override void OnActivated(Avatar target)
    {
        if (!gameObject.activeInHierarchy)
        {
            CrumbleParticles.Stop();
        }
    }

    protected override void OnDeactivated(Avatar target)
    {
        isDeactivating = true;
        if (gameObject.activeInHierarchy)
        {
            transform.parent = null;
            StartCoroutine(DoFadeAndDestroy());
        }
        else
        {
            CrumbleParticles.Stop();
            Destroy();
        }
    }

    private void OnDisable()
    {
        if (isDeactivating)
        {
            Object.Destroy(gameObject);
        }
    }

    private void Destroy()
    {
        StopAllCoroutines();
        Object.Destroy(gameObject);
    }

    private IEnumerator DoFadeAndDestroy()
    {
        CrumbleParticles.Stop();
        while (CrumbleParticles.particleCount > 0)
        {
            yield return 0;
        }
        Destroy();
    }
    private void Update() { }
}
