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

    public float Progress { get => default; }
    protected abstract NotificationLifetime Lifetime { get; }

    protected Notification() { }

    public virtual void Initialize(Dictionary<object, object> data) { }
    protected virtual void Update() { }
    public virtual void OnReturn() { }
    protected void Close() { }
}
