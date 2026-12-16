using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class RotationGizmo : GizmoBehaviour
    {
        private GizmoPlaneSlider3D _xSlider;
        private GizmoPlaneSlider3D _ySlider;
        private GizmoPlaneSlider3D _zSlider;
        private GizmoPlaneSlider3DCollection _axesSliders = new GizmoPlaneSlider3DCollection();
        private GizmoCap3D _midCap;
        private GizmoDblAxisRotationDrag3D _camXYRotationDrag = new GizmoDblAxisRotationDrag3D();
        private GizmoPlaneSlider2D _camLookSlider;
        [SerializeField]
        private RotationGizmoSettings3D _settings3D = new RotationGizmoSettings3D();
        [SerializeField]
        private RotationGizmoLookAndFeel3D _lookAndFeel3D = new RotationGizmoLookAndFeel3D();
        [SerializeField]
        private bool _useSnapEnableHotkey = true;
        private RotationGizmoSettings3D _sharedSettings3D;
        private RotationGizmoLookAndFeel3D _sharedLookAndFeel3D;

        public RotationGizmoSettings3D Settings3D { get => default; }
        public RotationGizmoLookAndFeel3D LookAndFeel3D { get => default; }

        public RotationGizmoSettings3D SharedSettings3D
        {
            get
            {
                return _sharedSettings3D;
            }
            set
            {
                _sharedSettings3D = value;
                SetupSharedSettings();
            }
        }

        public RotationGizmoLookAndFeel3D SharedLookAndFeel3D
        {
            get
            {
                return _sharedLookAndFeel3D;
            }
            set
            {
                _sharedLookAndFeel3D = value;
                SetupSharedLookAndFeel();
            }
        }

        public bool UseSnapEnableHotkey
        {
            get
            {
                return _useSnapEnableHotkey;
            }
            set
            {
                _useSnapEnableHotkey = value;
            }
        }

        public RotationGizmo() { }

        public float GetZoomFactor(Vector3 position) { return default; }
        public float GetZoomFactor(Vector3 position, Camera camera) { return default; }
        public bool OwnsHandle(int handleId) { return default; }
        public void SetMidCapHoverable(bool hoverable) { }
        public void SetSnapEnabled(bool isEnabled) { }
        public override void OnGizmoEnabled() { }
        public override void OnDetached() { }
        public override void OnEnabled() { }
        public override void OnDisabled() { }
        public override void OnAttached() { }
        public override void OnGizmoUpdateBegin() { }
        public override void OnGizmoRender(Camera camera) { }
        public override void OnGizmoAttemptHandleDragBegin(int handleId) { }
        private void UpdateCamLookSlider(Camera camera) { }
        private void SetupSharedLookAndFeel() { }
        private void SetupSharedSettings() { }
        private void OnGizmoTransformChanged(GizmoTransform gizmoTransform, GizmoTransform.ChangeData changeData) { }
    }
}
