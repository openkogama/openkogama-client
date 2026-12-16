using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public abstract class Notification : MonoBehaviour
{
    [HideInInspector]
    public NotificationObjectPool pool;
    public NotificationType Type;
    protected float timeSinceStart;

    public float Progress => timeSinceStart / (float)Lifetime;
    protected abstract NotificationLifetime Lifetime { get; }

    protected Notification() { }

    public virtual void Initialize(Dictionary<object, object> data)
    {
        timeSinceStart = 0f;
    }

    protected virtual void Update()
    {
        timeSinceStart += Time.deltaTime;
        if (timeSinceStart >= (float)Lifetime)
        {
            if (pool != null)
            {
                pool.Return(this);
            }
            OnReturn();
        }
    }

    public virtual void OnReturn()
    {
    }

    protected void Close()
    {
        timeSinceStart = (float)(Lifetime + 1);
    }
}
