using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class OpenInventoryNotification : Notification
{
    [SerializeField]
    private NotificationFade fader;
    private NotificationLifetime lifeTime;
    private int category;
    private int slot;

    protected override NotificationLifetime Lifetime { get => default; }

    public OpenInventoryNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    public void NotificationClicked() { }
}
