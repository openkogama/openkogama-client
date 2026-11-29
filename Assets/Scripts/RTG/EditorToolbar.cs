using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class EditorToolbar
    {
        [SerializeField]
        private Color _activeTabColor;
        [SerializeField]
        private int _numTabsPerRow;
        [SerializeField]
        private EditorToolbarTab[] _tabs;
        [SerializeField]
        private int _activeTabIndex;

        public int ActiveTabIndex { get => default; }
        public EditorToolbarTab ActiveTab { get => default; }
        public Color ActiveTabColor { get => default; set { } }
        public int NumTabsPerRow { get => default; set { } }
        public int NumTabs { get => default; }

        public EditorToolbar(EditorToolbarTab[] tabs, int numTabsPerRow, Color activeTabColor) { }

        public EditorToolbarTab GetTabByIndex(int tabIndex) { return default; }
    }
}
