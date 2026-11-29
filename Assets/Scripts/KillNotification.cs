using System;
using System.Collections.Generic;
using Gamestrap;
using MV.Common;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class KillNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text Label;
    [SerializeField]
    private EnhancedGradientEffect Background;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime { get => default; }

    public KillNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    public static string GetKillText(Dictionary<object, object> data, bool shotSelf) { return default; }
    public static string GetKillText(PlayerKilledByType type, bool shotSelf, string weaponName) { return default; }
}
