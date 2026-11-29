using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ModalNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text text;
    [SerializeField]
    private Image image;
    [SerializeField]
    private Sprite defaultSprite;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;
    private NotificationLifetime lifeTime;

    protected override NotificationLifetime Lifetime { get => default; }

    public ModalNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
}
