using System;
using UnityEngine;

public class AdNotification : Notification
{
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime => NotificationLifetime.Low;

    public AdNotification() { }
}
