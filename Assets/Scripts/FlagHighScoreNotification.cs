using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlagHighScoreNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text timeText;
    [SerializeField]
    private UnityEngine.UI.Text userNameText;
    [SerializeField]
    private NotificationFade fader;

    protected override NotificationLifetime Lifetime { get => default; }

    public FlagHighScoreNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private void DestroyNotification() { }
}
