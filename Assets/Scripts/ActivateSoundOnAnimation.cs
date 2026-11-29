using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateSoundOnAnimation : ActivateOnAnimationBase
{
    [SerializeField]
    private AudioSource sound;
    [SerializeField]
    private List<ActivationData> activationDataList;

    [Serializable]
    private struct ActivationData
    {
        public string activatingAnimation;
        public float activationDelay;
    }

    public ActivateSoundOnAnimation() { }

    public override void OnAvatarAnimationChange(string newAnimation) { }
    private IEnumerator PlaySound(float activationDelay) { return default; }
}
