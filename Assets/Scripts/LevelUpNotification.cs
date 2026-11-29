using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LevelUpNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text label;
    [SerializeField]
    private Image Icon;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;
    private Texture2D textureAsset;

    protected override NotificationLifetime Lifetime { get => default; }

    public LevelUpNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private void OnDestroy() { }
    private void BadgeCallback(UnityWebRequest www) { }
}
