using System;
using UnityEngine;

namespace RTG
{
    public abstract class GizmoPlaneDrag3D : GizmoDragSession
    {
        private bool _isSnapEnabled;
        private float _sensitivity;
        protected InputDevicePlaneDragSession3D _planeDragSession;

        public bool IsSnapEnabled { get => default; set { } }
        public float Sensitivity { get => default; set { } }
        public override bool IsActive { get => default; }

        protected GizmoPlaneDrag3D() { }

        protected override bool DoBeginSession() { return default; }
        protected override bool DoUpdateSession() { return default; }
        protected override void DoEndSession() { }
        protected bool CanSnap() { return default; }
        protected abstract Plane CalculateDragPlane();
    }
}
