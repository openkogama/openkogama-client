using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraHotkeys : Settings
    {
        [SerializeField]
        private Hotkeys _moveForward;
        [SerializeField]
        private Hotkeys _moveBack;
        [SerializeField]
        private Hotkeys _strafeLeft;
        [SerializeField]
        private Hotkeys _strafeRight;
        [SerializeField]
        private Hotkeys _moveUp;
        [SerializeField]
        private Hotkeys _moveDown;
        [SerializeField]
        private Hotkeys _pan;
        [SerializeField]
        private Hotkeys _lookAround;
        [SerializeField]
        private Hotkeys _orbit;

        public Hotkeys MoveForward => _moveForward;
        public Hotkeys MoveBack => _moveBack;
        public Hotkeys StrafeLeft => _strafeLeft;
        public Hotkeys StrafeRight => _strafeRight;
        public Hotkeys MoveUp => _moveUp;
        public Hotkeys MoveDown => _moveDown;
        public Hotkeys Pan => _pan;
        public Hotkeys LookAround => _lookAround;
        public Hotkeys Orbit => _orbit;

        public CameraHotkeys() { }
    }
}
