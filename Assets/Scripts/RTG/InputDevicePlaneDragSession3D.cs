using System;
using UnityEngine;

namespace RTG
{
    public class InputDevicePlaneDragSession3D
    {
        private Plane _plane;
        private Camera _raycastCamera;
        private Vector3 _dragPoint;
        private Vector3 _dragDelta;
        private Vector3 _accumDrag;
        private IInputDevice _inputDevice;
        private bool _isActive;

        public Plane Plane { get => default; set { } }
        public Camera RaycastCamera { get => default; set { } }
        public Vector3 DragPoint { get => default; }
        public Vector3 DragDelta { get => default; }
        public Vector3 AccumDrag { get => default; }
        public bool IsActive { get => default; }

        public InputDevicePlaneDragSession3D(IInputDevice inputDevice, Camera raycastCamera) { }

        public bool Begin() { return default; }
        public void End() { }
        public bool Update() { return default; }
        private bool UpdateDragPoint() { return default; }
    }
}
