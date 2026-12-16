using System;
using UnityEngine;

public class TimeoutClock
{
    private readonly float timeoutTime;
    private float lastTimeout;

    public TimeoutClock(float timeoutTime)
    {
        this.timeoutTime = timeoutTime;
        lastTimeout = Time.time;
    }

    public bool IsInTimeout()
    {
        float time = Time.time;
        if (time - lastTimeout < timeoutTime)
        {
            return true;
        }
        lastTimeout = time;
        return false;
    }
}
