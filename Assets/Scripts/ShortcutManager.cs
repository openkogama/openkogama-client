using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ShortcutManager : MonoBehaviour, IShortcutKeyRegister, IShortcutKeyUnRegister
{
    private Dictionary<KogamaControls, Stack<ShortcutKey>> shortCutKeys;
    private readonly HashSet<KogamaControls> alwaysActiveControls;

    private class ShortcutKey : IEquatable<ShortcutKey>
    {
        public readonly KogamaControls kogamaControl;
        public readonly KeyState keyState;
        public readonly UnityAction callback;

        public ShortcutKey(KogamaControls kogamaControl, KeyState keyState, UnityAction callback) { }

        public bool Equals(ShortcutKey other) { return default; }
    }

    public ShortcutManager() { }

    public void RegisterShortcutKey(KogamaControls kogamaControl, KeyState keyState, UnityAction callback) { }
    public void UnRegisterShortcutKey(KogamaControls kogamaControl, KeyState keyState) { }
    private void Update() { }
}
