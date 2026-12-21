using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

internal static class ScriptsHud
{
    private const int ClassLimit = 128;

    private static readonly Dictionary<string, string> aliases = new Dictionary<string, string>
    {
        { "hp", "GameMeterHealth" },
        { "xp", "GameMeterXP" },
        { "level", "LevelBadge" },
        { "coins", "GameMeterGameCoin" },
        { "points", "GameMeterGamePoints" },
        { "shield", "GameMeterShield" },
        { "time", "GameMeterRoundTime" },
        { "crosshair", "CrossHair" },
        { "chat", "ChatControllerUGUI" },
        { "hotbar", "InventoryController" },
        { "boosts", "BoostHUDControllerDesktop" },
        { "edit", "LeavePlayModeButton" },
        { "play", "EnterPlayModeButton" }
    };

    public static List<GameObject> Find(string element)
    {
        List<GameObject> found = new List<GameObject>();
        if (aliases.TryGetValue(element, out string type))
        {
            Collect(type, element == "crosshair" ? "ammoRoot" : null, found);
            return found;
        }
        if (element.Length > 1 && element[0] == '@')
        {
            if (ClassName(element.Substring(1)))
            {
                Collect(element.Substring(1), null, found);
            }
            return found;
        }
        foreach (object ui in new object[] { MVGameControllerBase.PlayModeUI, MVGameControllerBase.EditModeUI })
        {
            Component root = ui as Component;
            if (root == null)
            {
                continue;
            }
            Transform transform = element.Length == 0 ? root.transform : root.transform.Find(element);
            if (transform != null)
            {
                found.Add(transform.gameObject);
                return found;
            }
        }
        return found;
    }

    public static bool Shown(GameObject part)
    {
        return part.activeSelf && part.transform.localScale != Vector3.zero;
    }

    public static bool RootCanvas(GameObject part)
    {
        Canvas nearest = part.GetComponentInParent<Canvas>(includeInactive: true);
        if (nearest == null || nearest.gameObject != part)
        {
            return false;
        }
        Transform parent = part.transform.parent;
        return parent == null || parent.GetComponentInParent<Canvas>(includeInactive: true) == null;
    }

    private static bool ClassName(string name)
    {
        if (name.Length == 0 || name.Length > ClassLimit)
        {
            return false;
        }
        foreach (char c in name)
        {
            if (!(c < 128 && char.IsLetterOrDigit(c)) && c != '_' && c != '.' && c != '+')
            {
                return false;
            }
        }
        return true;
    }

    private static void Collect(string name, string also, List<GameObject> found)
    {
        Type type = typeof(ScriptsHud).Assembly.GetType(name);
        if (type == null || !typeof(Component).IsAssignableFrom(type))
        {
            return;
        }
        FieldInfo extra = also == null ? null : type.GetField(also, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        foreach (UnityEngine.Object item in UnityEngine.Object.FindObjectsByType(type, FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
        {
            Component component = (Component)item;
            if (component.GetComponentInParent<Canvas>(includeInactive: true) == null)
            {
                continue;
            }
            found.Add(component.gameObject);
            GameObject other = extra?.GetValue(component) as GameObject;
            if (other != null)
            {
                found.Add(other);
            }
        }
    }
}
