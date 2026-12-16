using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class SceneGridHotkeys : Settings
    {
        [SerializeField]
        private Hotkeys _gridUp;
        [SerializeField]
        private Hotkeys _gridDown;
        private Hotkeys _snapToCursorPickPoint;

        public Hotkeys GridUp => _gridUp;
        public Hotkeys GridDown => _gridDown;
        public Hotkeys SnapToCursorPickPoint => _snapToCursorPickPoint;

        public SceneGridHotkeys() { }
    }
}
