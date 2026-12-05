using System;
using System.Collections.Generic;
using UnityEngine;

public class KillPrimaryNotification : Notification
{
    [SerializeField]
    private NotificationFade fader;

    protected override NotificationLifetime Lifetime => NotificationLifetime.Low;

    public KillPrimaryNotification() { }

    public override void Initialize(Dictionary<object, object> data)
    {
        base.Initialize(data);
        fader.Activate();
    }
}
