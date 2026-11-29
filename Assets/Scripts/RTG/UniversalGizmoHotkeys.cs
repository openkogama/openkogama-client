using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class UniversalGizmoHotkeys : Settings
    {
        [SerializeField]
        private Hotkeys _enable2DMode;
        [SerializeField]
        private Hotkeys _enableVertexSnapping;

        public Hotkeys Enable2DMode { get => default; }
        public Hotkeys EnableVertexSnapping { get => default; }

        public UniversalGizmoHotkeys() { }
    }
}
