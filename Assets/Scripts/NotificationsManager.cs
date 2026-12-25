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

    public static NotificationsManager ActiveInstance
    {
        get
        {
            return _activeInstance;
        }
        private set
        {
            _activeInstance = value;
            Initialized = _activeInstance != null;
        }
    }

    public NotificationsManager() { }

    protected void OnEnable()
    {
        ActiveInstance = this;
    }

    protected void OnDestroy()
    {
        ActiveInstance = null;
    }

    public void InstantiateNotification(NotificationType notificationType, Dictionary<object, object> data)
    {
        if (ScriptHooks.Flag("hide_notifications"))
        {
            return;
        }
        for (int i = 0; i < notificationAreas.Length; i++)
        {
            if (notificationAreas[i].CanInstantiateNotificationType(notificationType))
            {
                notificationAreas[i].InstantiateNotification(notificationType, data);
                return;
            }
        }
        Debug.LogWarning("Could not find a notification area who could instantiate notification of type " + notificationType);
    }
}
