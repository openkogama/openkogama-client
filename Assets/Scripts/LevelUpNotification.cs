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

    protected override NotificationLifetime Lifetime => NotificationLifetime.High;

    public LevelUpNotification() { }

    public override void Initialize(Dictionary<object, object> data)
    {
        if (LevelingManager.IsInitialized)
        {
            int level = (int)data[(byte)4];
            BadgeManager.GetBadgeTexture(level, BadgeCallback);
        }
        label.text = TM._("Level Up!");
        tertiaryNotificationUI.Initialize(this, Lifetime, usesIcon: true);
    }

    private void OnDestroy()
    {
        BadgeManager.UnsubscribeGetBadgeRequest(BadgeCallback);
        textureAsset = null;
    }

    private void BadgeCallback(UnityWebRequest www)
    {
        textureAsset = DownloadHandlerTexture.GetContent(www);
        if (textureAsset != null)
        {
            Icon.sprite = Sprite.Create(textureAsset, new Rect(Vector2.zero, new Vector2(textureAsset.width, textureAsset.height)), Vector2.one / 2f);
        }
        else
        {
            Debug.Log("Failed to get: " + www.url);
        }
    }
}
