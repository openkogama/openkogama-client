using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class RareRewardNotification : Notification
{
    [SerializeField]
    private GameObject EpicPanel;
    [SerializeField]
    private GameObject LegendaryPanel;
    [SerializeField]
    private UnityEngine.UI.Text text;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime { get => default; }

    public RareRewardNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private string TypeToText(RewardType type) { return default; }
}
