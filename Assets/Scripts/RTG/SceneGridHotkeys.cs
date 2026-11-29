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

        public Hotkeys GridUp { get => default; }
        public Hotkeys GridDown { get => default; }
        public Hotkeys SnapToCursorPickPoint { get => default; }

        public SceneGridHotkeys() { }
    }
}
