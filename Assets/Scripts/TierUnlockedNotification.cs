using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class TierUnlockedNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text tierUnlockedText;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime => NotificationLifetime.Low;

    public TierUnlockedNotification() { }

    public override void Initialize(Dictionary<object, object> data)
    {
        base.Initialize(data);
        tierUnlockedText.text = " YOU HAVE UNLOCKED TIER " + data[(byte)4].ToString() + "!";
        tertiaryNotificationUI.Initialize(this, Lifetime, usesIcon: false);
    }
}
