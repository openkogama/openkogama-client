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

    protected override NotificationLifetime Lifetime => lifeTime;

    public GoldRewardNotification() { }

    public override void Initialize(Dictionary<object, object> data)
    {
        base.Initialize(data);
        lifeTime = (NotificationLifetime)data[(byte)2];
        tertiaryNotificationUI.Initialize(this, Lifetime, usesIcon: true);
    }

    public void RewardClicked()
    {
        if (!TimedPlayReward.RewardTracker.IsCollected)
        {
            if (TimedPlayReward.RewardTracker.CollectedChanged != null)
            {
                TimedPlayReward.RewardTracker.CollectedChanged();
            }
            Close();
        }
    }
}
