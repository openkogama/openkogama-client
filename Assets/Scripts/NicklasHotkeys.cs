using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public static class NicklasHotkeys
{
    private static Dictionary<KeyCode, Func<KeyCode, bool>> keyBindings;

    static NicklasHotkeys() { }

    public static void Handle() { }

    private static bool PushNotification(NotificationType type, Dictionary<object, object> data = null)
    {
        NotificationsManager.ActiveInstance.InstantiateNotification(type, data);
        return true;
    }
}
