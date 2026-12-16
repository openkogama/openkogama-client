using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class EditorToolbarTab
    {
        [SerializeField]
        private string _tooltip = "";
        [SerializeField]
        private string _text = "";
        [NonSerialized]
        private EditorToolbar _targetToolbar;
        [NonSerialized]
        private List<Settings> _targetSettings = new List<Settings>();

        public string Tooltip { get => default; set { } }
        public string Text { get => default; set { } }
        public EditorToolbar TargetToolbar { get => default; set { } }
        public int NumTargetSettings { get => default; }

        public EditorToolbarTab(string text, string tooltip)
        {
            if (text != null)
            {
                _text = text;
            }
            if (tooltip != null)
            {
                _tooltip = tooltip;
            }
        }

        public void AddTargetSettings(Settings targetSettings) { }
    }
}
