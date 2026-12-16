using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        Notification notification = ((!(objectPool != null)) ? Instantiate(allowedNotifications.FirstOrDefault((Notification n) => n.Type == notificationType)) : objectPool.GetPanel(notificationType));
        if (notification != null)
        {
            StartCoroutine(AddNotification(notification, data));
        }
        else
        {
            Debug.LogWarning("Notification is null");
        }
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
        if (gameObject != null && gameObject.activeInHierarchy)
        {
            if (objectPool != null)
            {
                return objectPool.CanInstantiateNotificationType(notificationType);
            }
            if (allowedNotifications != null)
            {
                return allowedNotifications.Any((Notification n) => n.Type == notificationType);
            }
            Debug.LogError("Notification types & object pool is null");
        }
        return false;
    }
}
