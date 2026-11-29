using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class GoldRewardNotification : Notification
{
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;
    private NotificationLifetime lifeTime;

    protected override NotificationLifetime Lifetime { get => default; }

    public GoldRewardNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    public void RewardClicked() { }
}
