using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class NextLevelRewardNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text goldAmount;
    [SerializeField]
    private UnityEngine.UI.Text levelText;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime => NotificationLifetime.SuperHigh;

    public NextLevelRewardNotification() { }

    public override void Initialize(Dictionary<object, object> data)
    {
        base.Initialize(data);
        levelText.text = string.Format(TM._("Level {0} Unlocks:"), MVGameControllerBase.Game.LevelRewardsManager.NextReward.Key);
        goldAmount.text = MVGameControllerBase.Game.LevelRewardsManager.NextReward.Value + "!";
        tertiaryNotificationUI.Initialize(this, Lifetime, usesIcon: false);
    }
}
