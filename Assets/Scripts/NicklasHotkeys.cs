using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public static class NicklasHotkeys
{
    private static Dictionary<KeyCode, Func<KeyCode, bool>> keyBindings = new Dictionary<KeyCode, Func<KeyCode, bool>>
    {
        {
            KeyCode.Comma,
            (KeyCode _) => PushNotification(NotificationType.ModalNotification, new Dictionary<object, object>
            {
                { (byte)1, "Test Modal" },
                { (byte)2, NotificationLifetime.SuperHigh }
            })
        }
    };

    static NicklasHotkeys() { }

    public static void Handle()
    {
        foreach (KeyValuePair<KeyCode, Func<KeyCode, bool>> keyBinding in keyBindings)
        {
            if (Input.GetKeyDown(keyBinding.Key))
            {
                if (keyBinding.Value(keyBinding.Key))
                {
                    Debug.Log("Successfully invoked hot key " + keyBinding.Key);
                }
                else
                {
                    Debug.Log("Failed invocation of hot key " + keyBinding.Key);
                }
            }
        }
    }

    private static bool PushNotification(NotificationType type, Dictionary<object, object> data = null)
    {
        NotificationsManager.ActiveInstance.InstantiateNotification(type, data);
        return true;
    }
}
