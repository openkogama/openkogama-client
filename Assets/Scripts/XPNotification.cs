using System;
using System.Collections.Generic;
using MV.WorldObject.Subscription;
using MV.WorldObject.Subscription.SubscriptionRules;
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

    protected override NotificationLifetime Lifetime => NotificationLifetime.High;

    public XPNotification() { }

    public override void Initialize(Dictionary<object, object> data)
    {
        base.Initialize(data);
        int num = int.Parse(data[(byte)4].ToString());
        _ = data[(byte)20];
        int num2 = num + 10;
        int num3 = num2 - num;
        AmountLabel.text = num2 + " XP!";
        if (num3 >= 0)
        {
            BoostLabel.text = "<i>(" + num3 + " from boost)</i>";
        }
        tertiaryNotificationUI.Initialize(this, Lifetime, usesIcon: false);
    }
}
