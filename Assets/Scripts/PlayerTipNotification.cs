using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerTipNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text tipText;
    [SerializeField]
    private NotificationFade fader;

    protected override NotificationLifetime Lifetime { get => default; }

    public PlayerTipNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
}
