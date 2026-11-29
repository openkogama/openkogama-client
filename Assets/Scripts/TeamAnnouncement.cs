using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TeamAnnouncement : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text teamColorText;
    [SerializeField]
    private NotificationFade fader;

    protected override NotificationLifetime Lifetime { get => default; }

    public TeamAnnouncement() { }

    public override void Initialize(Dictionary<object, object> data) { }
}
