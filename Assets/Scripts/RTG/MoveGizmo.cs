using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class MoveGizmo : GizmoBehaviour
    {
        private GizmoLineSlider3D _pXSlider;
        private GizmoLineSlider3D _pYSlider;
        private GizmoLineSlider3D _pZSlider;
        private GizmoLineSlider3D _nXSlider;
        private GizmoLineSlider3D _nYSlider;
        private GizmoLineSlider3D _nZSlider;
        private GizmoLineSlider3DCollection _axesSliders = new GizmoLineSlider3DCollection();
        private GizmoPlaneSlider3D _xySlider;
        private GizmoPlaneSlider3D _yzSlider;
        private GizmoPlaneSlider3D _zxSlider;
        private GizmoPlaneSlider3DCollection _dblSliders = new GizmoPlaneSlider3DCollection();
        private GizmoCap3D _midCap;
        private bool _isVertexSnapEnabled;
        private GizmoCap2D _vertSnapCap;
        private GizmoObjectVertexSnapDrag3D _vertexSnapDrag = new GizmoObjectVertexSnapDrag3D();
        private Vector3 _postVSnapPosRestore;
        private bool _is2DModeEnabled;
        private GizmoLineSlider2D _p2DModeXSlider;
        private GizmoLineSlider2D _p2DModeYSlider;
        private GizmoLineSlider2D _n2DModeXSlider;
        private GizmoLineSlider2D _n2DModeYSlider;
        private GizmoLineSlider2DCollection _2DModeSliders = new GizmoLineSlider2DCollection();
        private GizmoPlaneSlider2D _2DModeDblSlider;
        [SerializeField]
        private bool _useSnapEnableHotkey = true;
        [SerializeField]
        private bool _useVertSnapEnableHotkey;
        [SerializeField]
        private bool _use2DModeEnableHotkey = true;
        [SerializeField]
        private MoveGizmoHotkeys _hotkeys = new MoveGizmoHotkeys();
        [SerializeField]
        private MoveGizmoSettings2D _settings2D = new MoveGizmoSettings2D();
        [SerializeField]
        private MoveGizmoSettings3D _settings3D = new MoveGizmoSettings3D();
        [SerializeField]
        private MoveGizmoLookAndFeel2D _lookAndFeel2D = new MoveGizmoLookAndFeel2D();
        [SerializeField]
        private MoveGizmoLookAndFeel3D _lookAndFeel3D = new MoveGizmoLookAndFeel3D();
        private MoveGizmoHotkeys _sharedHotkeys;
        private MoveGizmoSettings2D _sharedSettings2D;
        private MoveGizmoSettings3D _sharedSettings3D;
        private MoveGizmoLookAndFeel2D _sharedLookAndFeel2D;
        private MoveGizmoLookAndFeel3D _sharedLookAndFeel3D;

        public MoveGizmoSettings2D Settings2D { get => default; }
        public MoveGizmoSettings3D Settings3D { get => default; }
        public MoveGizmoLookAndFeel2D LookAndFeel2D { get => default; }
        public MoveGizmoLookAndFeel3D LookAndFeel3D { get => default; }
        public MoveGizmoHotkeys Hotkeys { get => default; }

        public MoveGizmoSettings2D SharedSettings2D
        {
            get
            {
                return _sharedSettings2D;
            }
            set
            {
                _sharedSettings2D = value;
                SetupSharedSettings();
            }
        }

        public MoveGizmoSettings3D SharedSettings3D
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

        public MoveGizmoLookAndFeel2D SharedLookAndFeel2D
        {
            get
            {
                return _sharedLookAndFeel2D;
            }
            set
            {
                _sharedLookAndFeel2D = value;
                SetupSharedLookAndFeel();
            }
        }

        public MoveGizmoLookAndFeel3D SharedLookAndFeel3D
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

        public MoveGizmoHotkeys SharedHotkeys
        {
            get
            {
                return _sharedHotkeys;
            }
            set
            {
                _sharedHotkeys = value;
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

        public bool UseVertSnapEnableHotkey
        {
            get
            {
                return _useVertSnapEnableHotkey;
            }
            set
            {
                _useVertSnapEnableHotkey = value;
            }
        }

        public bool Use2DModeEnableHotkey
        {
            get
            {
                return _use2DModeEnableHotkey;
            }
            set
            {
                _use2DModeEnableHotkey = value;
            }
        }

        public enum VertexSnapState
        {
            SelectingPivot = 0,
            Snapping = 1,
            Inactive = 2
        }

        public MoveGizmo() { }

        public VertexSnapState GetVertexSnapState() { return default; }
        public float GetZoomFactor(Vector3 position) { return default; }
        public float GetZoomFactor(Vector3 position, Camera camera) { return default; }
        public bool OwnsHandle(int handleId) { return default; }
        public void SetAxesLinesHoverable(bool hoverable) { }
        public void SetSnapEnabled(bool isEnabled) { }
        public void SetVertexSnapEnabled(bool isEnabled) { }
        public void Set2DModeEnabled(bool isEnabled) { }

        public void SetVertexSnapTargetObjects(IEnumerable<GameObject> targetObjects)
        {
            _vertexSnapDrag.SetTargetObjects(targetObjects);
        }

        public override void OnAttached() { }
        public override void OnDetached() { }
        public override void OnEnabled() { }
        public override void OnDisabled() { }
        public override void OnGizmoEnabled() { }
        public override void OnGizmoUpdateBegin() { }
        public override void OnGizmoRender(Camera camera) { }
        public override void OnGizmoDragUpdate(int handleId) { }
        private void PlaceDblSlidersInSliderPlanes(Camera camera) { }
        private void SetupSharedLookAndFeel() { }
        private void SetupSharedSettings() { }
        private void Update2DGizmoPosition() { }
        private void Update2DModeHandlePositions() { }
        private void OnGizmoTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void Hide2DModeHandles() { }
    }
}
