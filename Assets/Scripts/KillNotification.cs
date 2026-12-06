using System;
using System.Collections.Generic;
using Gamestrap;
using MV.Common;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class KillNotification : Notification
{
    [SerializeField]
    private UnityEngine.UI.Text Label;
    [SerializeField]
    private EnhancedGradientEffect Background;
    [FormerlySerializedAs("TertiaryNotificationUI")]
    [SerializeField]
    private TertiaryNotificationUI tertiaryNotificationUI;

    protected override NotificationLifetime Lifetime => NotificationLifetime.Low;

    public KillNotification() { }

    public override void Initialize(Dictionary<object, object> data)
    {
        base.Initialize(data);
        MVPlayer mVPlayer = MVGameControllerBase.Game.MVPlayerContainer[(int)data[(byte)6]];
        MVPlayer mVPlayer2 = MVGameControllerBase.Game.MVPlayerContainer[(int)data[(byte)7]];
        bool shotSelf = false;
        if (mVPlayer2.UserProfileData.UserName == mVPlayer.UserProfileData.UserName)
        {
            shotSelf = true;
        }
        Color color;
        Color color2;
        if (MVGameControllerBase.Game.TeamManager.GetTeamList().Count > 1)
        {
            color = Styles.GetTeamColor(mVPlayer2.Team);
            color2 = Styles.GetTeamColor(mVPlayer.Team);
        }
        else
        {
            color = Styles.GetColor(ColorStyle.TeamNone);
            color2 = Styles.GetColor(ColorStyle.TeamNone);
        }
        Label.text = string.Format(GetKillText(data, shotSelf), Styles.ColorToHex(color), mVPlayer2.UserProfileData.UserName, Styles.ColorToHex(color2), mVPlayer.UserProfileData.UserName);
    }

    public static string GetKillText(Dictionary<object, object> data, bool shotSelf)
    {
        PlayerKilledByType type = (PlayerKilledByType)data[(byte)8];
        return GetKillText(type, shotSelf);
    }

    public static string GetKillText(PlayerKilledByType type, bool shotSelf, string weaponName) { return default; }
}
