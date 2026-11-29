using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateParticlesOnAnimation : ActivateOnAnimationBase
{
    [SerializeField]
    private ParticleSystem particles;
    [SerializeField]
    private List<ActivationData> activationDataList;

    [Serializable]
    private struct ActivationData
    {
        public string activatingAnimation;
        public float activationDelay;
    }

    public ActivateParticlesOnAnimation() { }

    public override void OnAvatarAnimationChange(string newAnimation) { }
    private IEnumerator PlayParticles(float activationDelay) { return default; }
}
