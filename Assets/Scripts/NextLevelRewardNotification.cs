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

    protected override NotificationLifetime Lifetime { get => default; }

    public NextLevelRewardNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
}
