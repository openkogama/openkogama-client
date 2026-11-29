using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class XPNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text AmountLabel;
    [SerializeField]
    private UnityEngine.UI.Text BoostLabel;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime { get => default; }

    public XPNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
}
