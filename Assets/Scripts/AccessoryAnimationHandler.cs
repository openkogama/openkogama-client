using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AccessoryAnimationHandler : ActivateOnAnimationBase
{
    [SerializeField]
    private Animation animations;
    [SerializeField]
    private List<AnimationData> animationData;
    private string currentCrossFadedAnimation;
    private bool shouldTransitionToNewAnimation;
    private const float crossfadeDuration = 0.2f;

    [Serializable]
    private struct AnimationData
    {
        public string animationName;
        public float animationSpeed;
        public string TransitionToAnimationName;
    }

    public AccessoryAnimationHandler() { }

    protected override void Start() { }
    public override void OnAvatarAnimationChange(string newAnimation) { }
    private new Avatar GetAvatar() { return default; }
    private bool HaveAnimationData(string animationName) { return default; }
    public void PlayAnimation(string animationName) { }
    private void ApplyAnimationSpeed(string animationName) { }
    public float GetAnimationSpeed(string animationName) { return default; }
    public void Initialize() { }
    public void SetAllAnimationToLooping() { }
    private IEnumerator TransitionToNewAnimation(float resetDelay, string transitionToAnimationName) { return default; }
    private void StartTransitioning(string transitionToAnimationName) { }
    private void StartCrossfading(string animationName) { }
    private void HandleNoIdleAnimation() { }
    private IEnumerator StopAnimationNextFrame() { return default; }
}
