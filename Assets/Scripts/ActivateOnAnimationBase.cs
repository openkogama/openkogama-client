using System;
using UnityEngine;

public abstract class ActivateOnAnimationBase : MonoBehaviour
{
    private MVAvatar mvAvatar;

    protected ActivateOnAnimationBase() { }

    protected virtual void Start() { }
    private void OnDestroy() { }
    private Avatar GetAvatar() { return default; }
    public abstract void OnAvatarAnimationChange(string newAnimation);
}
