using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WaitCountdownNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text countdownText;
    [SerializeField]
    private NotificationFade countDownFader;

    protected override NotificationLifetime Lifetime { get => default; }

    public WaitCountdownNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    protected override void Update() { }
    private void DestroyNotification() { }
}
