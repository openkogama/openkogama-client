using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BestFlagTimeNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text timeText;
    [SerializeField]
    private NotificationFade fader;

    protected override NotificationLifetime Lifetime { get => default; }

    public BestFlagTimeNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private void DestroyNotification() { }
}
