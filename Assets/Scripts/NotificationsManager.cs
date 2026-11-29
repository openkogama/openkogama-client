using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class NotificationsManager : MonoBehaviour
{
    [SerializeField]
    private NotificationArea[] notificationAreas;
    private static NotificationsManager _activeInstance;

    public static bool Initialized { get; private set; }
    public static NotificationsManager ActiveInstance { get => default; private set { } }

    public NotificationsManager() { }

    protected void OnEnable() { }
    protected void OnDestroy() { }
    public void InstantiateNotification(NotificationType notificationType, Dictionary<object, object> data) { }
}
