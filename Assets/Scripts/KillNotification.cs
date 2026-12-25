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
        object obj = data[(byte)8];
        string weaponName = (string)data.GetValueOrDefault((byte)19, "");
        return GetKillText((PlayerKilledByType)obj, shotSelf, weaponName);
    }

    public static string GetKillText(PlayerKilledByType type, bool shotSelf, string weaponName)
    {
        if (weaponName.Length > 30)
        {
            weaponName = weaponName.Substring(0, 27) + "...";
        }
        switch (type)
        {
        case PlayerKilledByType.AdvancedGhost:
            return TM._("<color=#{0}>{1}</color> was eliminated by an Oculus.");
        case PlayerKilledByType.BazookaGun:
            if (shotSelf)
            {
                return TM._("<color=#{0}>{1}</color> shot themselves with a bazooka.");
            }
            return TM._("<color=#{2}>{3}</color> eliminated <color=#{0}>{1}</color> with a bazooka.");
        case PlayerKilledByType.Crushed:
            return TM._("<color=#{0}>{1}</color> was crushed.");
        case PlayerKilledByType.Environmental:
            return TM._("<color=#{0}>{1}</color> was killed by the environment.");
        case PlayerKilledByType.Explosive:
            return TM._("<color=#{0}>{1}</color> blew up.");
        case PlayerKilledByType.FallOffWorld:
            return TM._("<color=#{0}>{1}</color> fell off the world.");
        case PlayerKilledByType.Fire:
            return TM._("<color=#{0}>{1}</color> was burned.");
        case PlayerKilledByType.FlameThrower:
            return TM._("<color=#{2}>{3}</color> incinerated <color=#{0}>{1}</color> with a flamethrower.");
        case PlayerKilledByType.Ghost:
            return TM._("<color=#{0}>{1}</color> got caught by a ghost.");
        case PlayerKilledByType.Impact:
            return TM._("<color=#{0}>{1}</color> hit the ground too hard.");
        case PlayerKilledByType.Mutant:
            return TM._("<color=#{2}>{3}</color> eliminated <color=#{0}>{1}</color> using mutant.");
        case PlayerKilledByType.None:
            return TM._("None");
        case PlayerKilledByType.MeleeWeapon:
        {
            string text = ((weaponName == "") ? TM._("a melee weapon.") : (weaponName + "."));
            return TM._("<color=#{2}>{3}</color> eliminated <color=#{0}>{1}</color> with ") + text;
        }
        case PlayerKilledByType.CustomGun:
        {
            string text2 = ((weaponName == "") ? TM._("a custom gun.") : (weaponName + "."));
            return TM._("<color=#{2}>{3}</color> eliminated <color=#{0}>{1}</color> with ") + text2;
        }
        case PlayerKilledByType.RailGun:
            return TM._("<color=#{2}>{3}</color> sniped <color=#{0}>{1}</color> with a railgun.");
        case PlayerKilledByType.Shotgun:
            return TM._("<color=#{2}>{3}</color> eliminated <color=#{0}>{1}</color> with a shotgun.");
        case PlayerKilledByType.Suicide:
            return TM._("<color=#{0}>{1}</color> respawned.");
        case PlayerKilledByType.RayHealGun:
            return TM._("<color=#{2}>{3}</color> leeched the life out of <color=#{0}>{1}</color>.");
        default:
            return TM._("<color=#{2}>{3}</color> eliminated <color=#{0}>{1}</color>.");
        }
    }
}
