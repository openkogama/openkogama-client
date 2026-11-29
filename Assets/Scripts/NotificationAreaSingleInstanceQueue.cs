using System;
using System.Collections.Generic;
using MV.Common;

public class NotificationAreaSingleInstanceQueue : NotificationArea
{
    private readonly Queue<NotificationQueueData> enqueuedNotifications;
    private bool shouldSkipDequeueCallback;
    private const float decayTime = 10f;

    private struct NotificationQueueData
    {
        public NotificationType notificationType;
        public Dictionary<object, object> data;
        public float startTime;
    }

    public NotificationAreaSingleInstanceQueue() { }

    public override void InstantiateNotification(NotificationType notificationType, Dictionary<object, object> data) { }
    private void Awake() { }
    private void QueueNotification(NotificationType notificationType, Dictionary<object, object> data) { }
    private void ShowNotification(NotificationType notificationType, Dictionary<object, object> data) { }
    private void OnActiveInstancesChanged() { }
}
