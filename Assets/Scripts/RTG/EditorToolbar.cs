using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class EditorToolbar
    {
        [SerializeField]
        private Color _activeTabColor = Color.green;
        [SerializeField]
        private int _numTabsPerRow = 3;
        [SerializeField]
        private EditorToolbarTab[] _tabs;
        [SerializeField]
        private int _activeTabIndex;

        public int ActiveTabIndex => _activeTabIndex;
        public EditorToolbarTab ActiveTab { get => default; }

        public Color ActiveTabColor
        {
            get
            {
                return _activeTabColor;
            }
            set
            {
                _activeTabColor = value;
            }
        }

        public int NumTabsPerRow { get => default; set { } }
        public int NumTabs => _tabs.Length;

        public EditorToolbar(EditorToolbarTab[] tabs, int numTabsPerRow, Color activeTabColor)
        {
            _tabs = tabs;
            _numTabsPerRow = numTabsPerRow;
            _activeTabColor = activeTabColor;
        }

        public EditorToolbarTab GetTabByIndex(int tabIndex) { return default; }
    }
}
