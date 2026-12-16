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

    protected override void OnActivated(Avatar target)
    {
        base.transform.SetParent(target.mvAvatar.Body.BodyData.GetPartBone(BodyData.PartIndex.Head), worldPositionStays: false);
        target.StartBlinking(BlinkType.HealingMat);
        if (!base.gameObject.activeInHierarchy)
        {
            healingParticles.Stop();
        }
    }

    protected override void OnDeactivated(Avatar target)
    {
        target.StopBlinking(BlinkType.HealingMat);
        isDeactivating = true;
        if (base.gameObject.activeInHierarchy)
        {
            base.transform.parent = null;
            StartCoroutine(DoFadeAndDestroy());
        }
        else
        {
            healingParticles.Stop();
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
        healingParticles.Stop();
        while (healingParticles.particleCount > 0)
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
