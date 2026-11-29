using System;
using UnityEngine;

public class AdNotification : Notification
{
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime { get => default; }

    public AdNotification() { }
}
