using System;
using UnityEngine;

public class ScaleAnimationBase : MonoBehaviour
{
    protected State state;
    protected Vector3 originalScale = Vector3.one;
    [SerializeField]
    protected Transform target;
    [SerializeField]
    private State testState;
    public OnScaleAnimationStoppedDelegate OnScaleAnimationStopped;

    public Vector3 OriginalScale => originalScale;

    public delegate void OnScaleAnimationStoppedDelegate(float extraTime);

    protected enum State
    {
        None = 0,
        Stopped = 1,
        Playing = 2
    }

    public ScaleAnimationBase() { }

    public void ResetScaleAnimation()
    {
        target.localScale = originalScale;
        state = State.Stopped;
    }

    public virtual void Stop()
    {
        target.localScale = originalScale;
        state = State.Stopped;
    }

    protected void Test()
    {
        if (testState == State.Playing)
        {
            Play();
            testState = State.None;
        }
    }

    public virtual void Play(float offsetTime = 0f)
    {
    }

    public void SetTarget(Transform target)
    {
        if (this.target == null)
        {
            this.target = target;
            originalScale = target.localScale;
        }
        else
        {
            Debug.LogError("Target already set");
        }
    }

    public bool IsPlaying()
    {
        return state == State.Playing;
    }
}
