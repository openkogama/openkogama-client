using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class UniversalGizmoHotkeys : Settings
    {
        [SerializeField]
        private Hotkeys _enable2DMode = new Hotkeys("Enable 2D mode", new HotkeysStaticData { CanHaveMouseButtons = false })
        {
            Key = KeyCode.None,
            LShift = true
        };
        [SerializeField]
        private Hotkeys _enableVertexSnapping = new Hotkeys("Enable vertex snapping", new HotkeysStaticData { CanHaveMouseButtons = false })
        {
            Key = KeyCode.V,
            UseStrictModifierCheck = false
        };

        public Hotkeys Enable2DMode => _enable2DMode;
        public Hotkeys EnableVertexSnapping => _enableVertexSnapping;

        public UniversalGizmoHotkeys() { }
    }
}
