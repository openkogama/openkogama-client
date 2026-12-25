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

    protected override void OnActivated(Avatar target)
    {
        base.transform.SetParent(target.mvAvatar.Body.BodyData.GetPartBone(BodyData.PartIndex.Head), worldPositionStays: false);
        target.StartBlinking(BlinkType.Lethal);
        if (!base.gameObject.activeInHierarchy)
        {
            lethalParticles.Stop();
        }
    }

    protected override void OnDeactivated(Avatar target)
    {
        target.StopBlinking(BlinkType.Lethal);
        isDeactivating = true;
        if (base.gameObject.activeInHierarchy)
        {
            base.transform.parent = null;
            StartCoroutine(DoFadeAndDestroy());
        }
        else
        {
            lethalParticles.Stop();
            Destroy();
        }
    }

    private void OnDisable()
    {
        if (isDeactivating)
        {
            UnityEngine.Object.Destroy(base.gameObject);
        }
    }

    private IEnumerator DoFadeAndDestroy()
    {
        lethalParticles.Stop();
        while (lethalParticles.particleCount > 0)
        {
            yield return 0;
        }
        Destroy();
    }

    private void Destroy()
    {
        StopAllCoroutines();
        UnityEngine.Object.Destroy(base.gameObject);
    }
}
