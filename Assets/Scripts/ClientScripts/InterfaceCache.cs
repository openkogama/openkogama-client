using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Scripting;

[Preserve]
public static class InterfaceCache
{
    private const float CanvasInterval = 0.5f;
    private const float EntryInterval = 1f;
    private const float TouchInterval = 0.3f;

    private sealed class Entry
    {
        public GameObject[] objects;
        public int stamp;
        public float until;
    }

    private static readonly Dictionary<(Type, string), Entry> entries = new Dictionary<(Type, string), Entry>();
    private static readonly List<Canvas> roots = new List<Canvas>();
    private static readonly List<LobbyStateButton> buttons = new List<LobbyStateButton>();
    private static LobbyStateButton[] shown = Array.Empty<LobbyStateButton>();
    private static Canvas[] canvases = Array.Empty<Canvas>();
    private static float canvasAt = -1f;
    private static int frame = -1;
    private static int stamp;
    private static int shift;

    public static Canvas[] Canvases
    {
        get
        {
            Refresh();
            return canvases;
        }
    }

    [Preserve]
    public static GameObject[] Find(Type type, string also)
    {
        Refresh();
        if (entries.TryGetValue((type, also), out Entry entry) && (entry.stamp == stamp || (TouchControls.Available && Time.unscaledTime < entry.until - EntryInterval + TouchInterval)) && Time.unscaledTime < entry.until && Array.TrueForAll(entry.objects, item => item != null))
        {
            return entry.objects;
        }
        HashSet<GameObject> objects = new HashSet<GameObject>();
        FieldInfo field = string.IsNullOrEmpty(also) ? null : type.GetField(also, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        foreach (Canvas root in roots)
        {
            foreach (Component component in root.GetComponentsInChildren(type, true))
            {
                objects.Add(component.gameObject);
                if (field != null && field.GetValue(component) is GameObject extra && extra != null)
                {
                    objects.Add(extra);
                }
            }
        }
        GameObject[] result = new GameObject[objects.Count];
        objects.CopyTo(result);
        entries[(type, also)] = new Entry { objects = result, stamp = stamp, until = Time.unscaledTime + EntryInterval };
        return result;
    }

    [Preserve]
    public static LobbyStateButton[] Buttons()
    {
        buttons.Clear();
        foreach (GameObject item in Find(typeof(LobbyStateButton), null))
        {
            if (item.activeInHierarchy && item.TryGetComponent(out LobbyStateButton button))
            {
                buttons.Add(button);
            }
        }
        if (buttons.Count != shown.Length || !buttons.TrueForAll(button => Array.IndexOf(shown, button) >= 0))
        {
            shown = buttons.ToArray();
        }
        return shown;
    }

    private static void Refresh()
    {
        if (frame == Time.frameCount)
        {
            return;
        }
        frame = Time.frameCount;
        if (Time.unscaledTime >= canvasAt || roots.Exists(root => root == null))
        {
            canvasAt = Time.unscaledTime + CanvasInterval;
            Collect();
        }
        stamp = shift;
        foreach (Canvas root in roots)
        {
            stamp = stamp * 31 + root.transform.hierarchyCount;
        }
    }

    private static void Collect()
    {
        canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        shift = 17;
        roots.Clear();
        foreach (Canvas canvas in canvases)
        {
            Transform parent = canvas.transform.parent;
            if (parent == null || parent.GetComponentInParent<Canvas>(true) == null)
            {
                roots.Add(canvas);
                shift += canvas.GetInstanceID();
            }
        }
    }
}
