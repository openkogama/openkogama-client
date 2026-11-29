using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;

public class NotificationObjectPool : MonoBehaviour
{
    [SerializeField]
    private List<NotificationObjectPoolElement> Elements;
    private List<Notification> Instances;
    private List<Notification> ActiveInstances;
    public Action OnActiveInstancesChanged;

    public int ActivateInstancesCount { get => default; }

    public NotificationObjectPool() { }

    public bool CanInstantiateNotificationType(NotificationType notificationType) { return default; }
    private void Awake() { }
    public void ReturnAllExistingNotifications() { }
    public Notification GetPanel(NotificationType type) { return default; }
    public void Return(Notification notification) { }
    private Notification CreateTempPanel(NotificationType type) { return default; }
    private void AddToActiveInstances(Notification notification) { }
    private void RemoveFromActiveInstances(Notification notification) { }
}
