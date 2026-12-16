using System;

namespace RTG
{
    public abstract class GizmoScreenDrag : GizmoDragSession
    {
        private bool _isSnapEnabled;
        private float _sensitivity = 1f;
        protected InputDeviceScreenDragSession _screenDragSession;

        public bool IsSnapEnabled
        {
            get
            {
                return _isSnapEnabled;
            }
            set
            {
                _isSnapEnabled = value;
            }
        }

        public float Sensitivity { get => default; set { } }
        public override bool IsActive { get => default; }

        protected GizmoScreenDrag() { }

        protected override bool DoBeginSession() { return default; }
        protected override bool DoUpdateSession() { return default; }
        protected override void DoEndSession() { }

        protected bool CanSnap()
        {
            return _isSnapEnabled;
        }
    }
}
