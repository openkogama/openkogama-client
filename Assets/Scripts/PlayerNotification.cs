using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PlayerNotification : Notification
{
    [SerializeField]
    protected UnityEngine.UI.Text NameLabel;
    [SerializeField]
    private Image BadgeImage;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    protected TertiaryNotificationUI tertiaryNotificationUI;
    private MVPlayer player;
    private Texture2D badgeTextureAsset;
    private const int PrestigiousLevelRequirement = 25;
    protected NotificationLifetime lifeTime;

    protected override NotificationLifetime Lifetime { get => default; }

    public PlayerNotification() { }

    public override void Initialize(Dictionary<object, object> data) { }
    private void OnDestroy() { }
    private void BadgeCallback(UnityWebRequest www) { }
}
