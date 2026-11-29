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

        public Hotkeys MoveForward { get => default; }
        public Hotkeys MoveBack { get => default; }
        public Hotkeys StrafeLeft { get => default; }
        public Hotkeys StrafeRight { get => default; }
        public Hotkeys MoveUp { get => default; }
        public Hotkeys MoveDown { get => default; }
        public Hotkeys Pan { get => default; }
        public Hotkeys LookAround { get => default; }
        public Hotkeys Orbit { get => default; }

        public CameraHotkeys() { }
    }
}
