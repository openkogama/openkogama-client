using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class UniversalGizmo : GizmoBehaviour
    {
        private GizmoLineSlider3D _mvPXSlider;
        private GizmoLineSlider3D _mvPYSlider;
        private GizmoLineSlider3D _mvPZSlider;
        private GizmoLineSlider3D _mvNXSlider;
        private GizmoLineSlider3D _mvNYSlider;
        private GizmoLineSlider3D _mvNZSlider;
        private GizmoLineSlider3DCollection _mvAxesSliders = new GizmoLineSlider3DCollection();
        private GizmoPlaneSlider3D _mvXYSlider;
        private GizmoPlaneSlider3D _mvYZSlider;
        private GizmoPlaneSlider3D _mvZXSlider;
        private GizmoPlaneSlider3DCollection _mvDblSliders = new GizmoPlaneSlider3DCollection();
        private bool _isMvVertexSnapEnabled;
        private GizmoCap2D _mvVertSnapCap;
        private GizmoObjectVertexSnapDrag3D _mvVertexSnapDrag = new GizmoObjectVertexSnapDrag3D();
        private Vector3 _mvPostVSnapPosRestore;
        private GizmoLineSlider2D _mvP2DModeXSlider;
        private GizmoLineSlider2D _mvP2DModeYSlider;
        private GizmoLineSlider2D _mvN2DModeXSlider;
        private GizmoLineSlider2D _mvN2DModeYSlider;
        private GizmoLineSlider2DCollection _mv2DModeSliders = new GizmoLineSlider2DCollection();
        private GizmoPlaneSlider2D _mv2DModeDblSlider;
        private GizmoPlaneSlider3D _rtXSlider;
        private GizmoPlaneSlider3D _rtYSlider;
        private GizmoPlaneSlider3D _rtZSlider;
        private GizmoPlaneSlider3DCollection _rtAxesSliders = new GizmoPlaneSlider3DCollection();
        private GizmoCap3D _rtMidCap;
        private GizmoDblAxisRotationDrag3D _rtCamXYRotationDrag = new GizmoDblAxisRotationDrag3D();
        private GizmoPlaneSlider2D _rtCamLookSlider;
        private GizmoCap3D _scMidCap;
        private GizmoUniformScaleDrag3D _scUnformScaleDrag = new GizmoUniformScaleDrag3D();
        private GizmoScaleGuide _scScaleGuide = new GizmoScaleGuide();
        private IEnumerable<GameObject> _scScaleGuideTargetObjects;
        private bool _is2DModeEnabled;
        [SerializeField]
        private UniversalGizmoSettings2D _settings2D = new UniversalGizmoSettings2D();
        private UniversalGizmoSettings2D _sharedSettings2D;
        [SerializeField]
        private UniversalGizmoSettings3D _settings3D = new UniversalGizmoSettings3D();
        private UniversalGizmoSettings3D _sharedSettings3D;
        [SerializeField]
        private UniversalGizmoLookAndFeel2D _lookAndFeel2D = new UniversalGizmoLookAndFeel2D();
        private UniversalGizmoLookAndFeel2D _sharedLookAndFeel2D;
        [SerializeField]
        private UniversalGizmoLookAndFeel3D _lookAndFeel3D = new UniversalGizmoLookAndFeel3D();
        private UniversalGizmoLookAndFeel3D _sharedLookAndFeel3D;
        [SerializeField]
        private UniversalGizmoHotkeys _hotkeys = new UniversalGizmoHotkeys();
        private UniversalGizmoHotkeys _sharedHotkeys;
        [SerializeField]
        private bool _useSnapEnableHotkey = true;
        [SerializeField]
        private bool _useVertSnapEnableHotkey;
        [SerializeField]
        private bool _use2DModeEnableHotkey = true;

        public UniversalGizmoSettings2D Settings2D { get => default; }

        public UniversalGizmoSettings2D SharedSettings2D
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

        public UniversalGizmoSettings3D Settings3D { get => default; }

        public UniversalGizmoSettings3D SharedSettings3D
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

        public UniversalGizmoLookAndFeel2D LookAndFeel2D { get => default; }

        public UniversalGizmoLookAndFeel2D SharedLookAndFeel2D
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

        public UniversalGizmoLookAndFeel3D LookAndFeel3D { get => default; }

        public UniversalGizmoLookAndFeel3D SharedLookAndFeel3D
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

        public UniversalGizmoHotkeys Hotkeys { get => default; }

        public UniversalGizmoHotkeys SharedHotkeys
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

        public enum MvVertexSnapState
        {
            SelectingPivot = 0,
            Snapping = 1,
            Inactive = 2
        }

        public UniversalGizmo() { }

        public MvVertexSnapState GetMvVertexSnapState() { return default; }
        public float GetMvZoomFactor(Vector3 position) { return default; }
        public float GetMvZoomFactor(Vector3 position, Camera camera) { return default; }
        public float GetRtZoomFactor(Vector3 position) { return default; }
        public float GetRtZoomFactor(Vector3 position, Camera camera) { return default; }
        public float GetScZoomFactor(Vector3 position) { return default; }
        public float GetScZoomFactor(Vector3 position, Camera camera) { return default; }
        public bool IsDraggingMoveHandle() { return default; }
        public bool IsDraggingRotationHandle() { return default; }
        public bool IsDraggingScaleHandle() { return default; }
        public bool IsMoveHandle(int handleId) { return default; }
        public bool IsRotationHandle(int handleId) { return default; }
        public bool IsScaleHandle(int handleId) { return default; }
        public bool OwnsHandle(int handleId) { return default; }
        public void SetSnapEnabled(bool isEnabled) { }
        public void SetMvVertexSnapEnabled(bool isEnabled) { }
        public void Set2DModeEnabled(bool isEnabled) { }

        public void SetMvVertexSnapTargetObjects(IEnumerable<GameObject> targetObjects)
        {
            _mvVertexSnapDrag.SetTargetObjects(targetObjects);
        }

        public void SetMvAxesLinesHoverable(bool hoverable) { }
        public void SetRtMidCapHoverable(bool hoverable) { }

        public void SetScaleGuideTargetObjects(IEnumerable<GameObject> targetObjects)
        {
            _scScaleGuideTargetObjects = targetObjects;
        }

        public override void OnAttached() { }
        public override void OnDetached() { }
        public override void OnEnabled() { }
        public override void OnDisabled() { }
        public override void OnGizmoEnabled() { }
        public override void OnGizmoUpdateBegin() { }
        public override void OnGizmoRender(Camera camera) { }
        public override void OnGizmoDragUpdate(int handleId) { }
        public override void OnGizmoDragBegin(int handleId) { }
        public override void OnGizmoDragEnd(int handleId) { }
        public override void OnGizmoAttemptHandleDragBegin(int handleId) { }
        private void PlaceMvDblSlidersInSliderPlanes(Camera camera) { }
        private void SetupSharedLookAndFeel() { }
        private void SetupSharedSettings() { }
        private void Update2DGizmoPosition() { }
        private void Update2DModeHandlePositions() { }
        private void OnGizmoTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void Hide2DModeHandles() { }
        private void UpdateRtCamLookSlider(Camera camera) { }

        private void SetMoveHandlesVisible(bool visible)
        {
            _mvDblSliders.SetVisible(visible, true);
            _mvAxesSliders.SetVisible(visible);
            _mvAxesSliders.Set3DCapsVisible(visible);
        }

        private void SetRotationHandlesVisible(bool visible) { }
        private void SetScaleHandlesVisible(bool visible) { }
    }
}
