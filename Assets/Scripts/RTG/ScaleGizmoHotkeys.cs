using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ScaleGizmoHotkeys : Settings
    {
        [SerializeField]
        private Hotkeys _changeMultiAxisMode;

        public Hotkeys ChangeMultiAxisMode => _changeMultiAxisMode;

        public ScaleGizmoHotkeys() { }
    }
}
