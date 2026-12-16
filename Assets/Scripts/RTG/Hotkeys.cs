using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class Hotkeys
    {
        private static List<KeyCode> _availableKeys;
        private static List<string> _availableKeyNames;
        private const int _maxNumberOfKeys = 2;
        [SerializeField]
        private bool _isEnabled;
        [SerializeField]
        private KeyCode _key;
        [SerializeField]
        private bool _lCmd;
        [SerializeField]
        private bool _lAlt;
        [SerializeField]
        private bool _lShift;
        [SerializeField]
        private bool _useStrictModifierCheck;
        [SerializeField]
        private bool _lMouseBtn;
        [SerializeField]
        private bool _rMouseBtn;
        [SerializeField]
        private bool _mMouseBtn;
        [SerializeField]
        private bool _useStrictMouseCheck;
        [SerializeField]
        private string _name;
        [NonSerialized]
        private List<Hotkeys> _potentialOverlaps;
        [SerializeField]
        private HotkeysStaticData _staticData;

        public static List<KeyCode> AvailableKeys { get => default; }
        public static List<string> AvailableKeyNames { get => default; }

        public bool IsEnabled
        {
            get
            {
                return _isEnabled;
            }
            set
            {
                _isEnabled = value;
            }
        }

        public string Name => _name;
        public KeyCode Key { get => default; set { } }

        public bool LCmd
        {
            get
            {
                return _lCmd;
            }
            set
            {
                _lCmd = value;
            }
        }

        public bool LAlt
        {
            get
            {
                return _lAlt;
            }
            set
            {
                _lAlt = value;
            }
        }

        public bool LShift
        {
            get
            {
                return _lShift;
            }
            set
            {
                _lShift = value;
            }
        }

        public bool LMouseButton
        {
            get
            {
                return _lMouseBtn;
            }
            set
            {
                _lMouseBtn = value;
            }
        }

        public bool RMouseButton
        {
            get
            {
                return _rMouseBtn;
            }
            set
            {
                _rMouseBtn = value;
            }
        }

        public bool MMouseButton
        {
            get
            {
                return _mMouseBtn;
            }
            set
            {
                _mMouseBtn = value;
            }
        }

        public bool UseStrictMouseCheck
        {
            get
            {
                return _useStrictMouseCheck;
            }
            set
            {
                _useStrictMouseCheck = value;
            }
        }

        public bool UseStrictModifierCheck
        {
            get
            {
                return _useStrictModifierCheck;
            }
            set
            {
                _useStrictModifierCheck = value;
            }
        }

        static Hotkeys() { }
        public Hotkeys(string name) { }
        public Hotkeys(string name, HotkeysStaticData staticData) { }

        public static void EstablishPotentialOverlaps(List<Hotkeys> hotkeysCollection) { }
        public int GetNumModifiers() { return default; }
        public int GetNumMouseButtons() { return default; }
        public List<MouseButton> GetAllUsedMouseButtons() { return default; }
        public bool UsesMouseButtons(List<MouseButton> buttons) { return default; }
        public List<KeyCode> GetAllUsedModifiers() { return default; }
        public bool UsesModifiers(List<KeyCode> modifiers) { return default; }
        public void AddPotentialOverlap(Hotkeys hotkeys) { }
        public bool ContainsPotentialOverlap(Hotkeys hotkeys) { return default; }
        public bool IsOverlappedBy(Hotkeys hotkeys) { return default; }
        public bool IsActive(bool checkForOverlaps = true) { return default; }
        public bool IsActiveInFrame(bool checkForOverlaps = true) { return default; }
        public bool HasNoKeys() { return default; }
        public bool HasNoModifiers() { return default; }
        public bool HasNoMouseButtons() { return default; }
        public bool IsEmpty() { return default; }
        private bool IsAnyModifierKeyPressed() { return default; }
        private bool IsAnyMouseButtonPressed() { return default; }
    }
}
