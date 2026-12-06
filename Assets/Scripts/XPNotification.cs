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
        int membersCount = (int)data[(byte)19];
        int boostedXp = MVGameControllerBase.Game.LocalPlayer.SubscriptionRules.GetRule<XpBooster>(SubscriptionBenefit.XPBoost).GetBoostedXp(num, membersCount);
        int num2 = boostedXp - num;
        if (num2 > 0)
        {
            AmountLabel.text = boostedXp.ToString() + " XP! (" + num2 + " from boost)";
            boostedNotification.SetActive(value: true);
            defaultNotification.SetActive(value: false);
        }
        else
        {
            AmountLabel.text = boostedXp + " XP!";
            boostedNotification.SetActive(value: false);
            defaultNotification.SetActive(value: true);
            timeSinceStart = (float)Lifetime - 5f;
        }
        boostedBehaviour.Initialize(boostedXp, num);
    }
}
