using System;
using UnityEngine;

public class ScaleAnimationBase : MonoBehaviour
{
    protected State state;
    protected Vector3 originalScale;
    [SerializeField]
    protected Transform target;
    [SerializeField]
    private State testState;
    public OnScaleAnimationStoppedDelegate OnScaleAnimationStopped;

    public Vector3 OriginalScale { get => default; }

    public delegate void OnScaleAnimationStoppedDelegate(float extraTime);

    protected enum State
    {
        None = 0,
        Stopped = 1,
        Playing = 2
    }

    public ScaleAnimationBase() { }

    public void ResetScaleAnimation() { }
    public virtual void Stop() { }
    protected void Test() { }
    public virtual void Play(float offsetTime = 0f) { }
    public void SetTarget(Transform target) { }
    public bool IsPlaying() { return default; }
}
