using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class TertiaryNotificationUI : MonoBehaviour
{
    private const float TARGET_FADEOUT_TIME = 0.15f;
    private const float TARGET_FADEIN_TIME = 0.1f;
    [SerializeField]
    private Image icon;
    private CanvasGroup canvasGroup;
    private Notification notification;
    private NotificationLifetime lifetime;

    public TertiaryNotificationUI() { }

    public void Initialize(Notification n, NotificationLifetime l, bool usesIcon) { }
    private IEnumerator NotificationAnimation() { return default; }
    private void OnDisable() { }
    private void OnDestroy() { }
}
