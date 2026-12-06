using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class TouristRegisterNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text label;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime => NotificationLifetime.High;

    public TouristRegisterNotification() { }

    public override void Initialize(Dictionary<object, object> data)
    {
        base.Initialize(data);
        label.text = TM._("Unlock chat by signing up here!");
        tertiaryNotificationUI.Initialize(this, Lifetime, usesIcon: true);
    }
}
