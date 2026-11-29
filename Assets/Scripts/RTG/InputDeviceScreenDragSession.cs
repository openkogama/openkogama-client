using System;
using UnityEngine;

namespace RTG
{
    public class InputDeviceScreenDragSession
    {
        private Vector2 _dragPoint;
        private Vector2 _dragDelta;
        private Vector2 _accumDrag;
        private IInputDevice _inputDevice;
        private bool _isActive;

        public Vector2 DragPoint { get => default; }
        public Vector2 DragDelta { get => default; }
        public Vector2 AccumDrag { get => default; }
        public bool IsActive { get => default; }

        public InputDeviceScreenDragSession(IInputDevice inputDevice) { }

        public bool Begin() { return default; }
        public void End() { }
        public bool Update() { return default; }
        private bool UpdateDragPoint() { return default; }
    }
}
