using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ScaleGizmoHotkeys : Settings
    {
        [SerializeField]
        private Hotkeys _changeMultiAxisMode = new Hotkeys("Change multi-axis mode", new HotkeysStaticData { CanHaveMouseButtons = false })
        {
            Key = KeyCode.None,
            LShift = true
        };

        public Hotkeys ChangeMultiAxisMode => _changeMultiAxisMode;

        public ScaleGizmoHotkeys() { }
    }
}
