using System;
using System.Collections;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.UI;

public class NotificationArea : MonoBehaviour
{
    [SerializeField]
    protected NotificationObjectPool objectPool;
    [SerializeField]
    protected RectTransform contentHolderTransform;
    [SerializeField]
    protected List<Notification> allowedNotifications;

    public NotificationArea() { }

    public virtual void InstantiateNotification(NotificationType notificationType, Dictionary<object, object> data)
    {
        Notification panel = objectPool.GetPanel(notificationType);
        if (panel == null)
        {
            Debug.LogWarning("Notification is null");
            return;
        }
        panel.transform.SetParent(contentHolderTransform, worldPositionStays: false);
        panel.Initialize(data);
    }

    private IEnumerator AddNotification(Notification notification, Dictionary<object, object> data)
    {
        notification.Initialize(data);
        yield return null;
        notification.transform.SetParent(contentHolderTransform, false);
        notification.transform.SetAsFirstSibling();
        LayoutRebuilder.ForceRebuildLayoutImmediate(notification.GetComponent<RectTransform>());
    }

    public bool CanInstantiateNotificationType(NotificationType notificationType)
    {
        return objectPool.CanInstantiateNotificationType(notificationType);
    }
}
