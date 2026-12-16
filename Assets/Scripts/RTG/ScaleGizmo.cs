using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ScaleGizmo : GizmoBehaviour
    {
        private GizmoLineSlider3D _pstvXSlider;
        private GizmoLineSlider3D _pstvYSlider;
        private GizmoLineSlider3D _pstvZSlider;
        private GizmoLineSlider3D _negXSlider;
        private GizmoLineSlider3D _negYSlider;
        private GizmoLineSlider3D _negZSlider;
        private GizmoLineSlider3DCollection _axesSliders = new GizmoLineSlider3DCollection();
        private GizmoMultiAxisScaleMode _multiAxisScaleMode;
        private GizmoPlaneSlider3D _xySlider;
        private GizmoPlaneSlider3D _yzSlider;
        private GizmoPlaneSlider3D _zxSlider;
        private GizmoPlaneSlider3DCollection _dblSliders = new GizmoPlaneSlider3DCollection();
        private GizmoCap3D _midCap;
        private GizmoUniformScaleDrag3D _unformScaleDrag = new GizmoUniformScaleDrag3D();
        private GizmoScaleGuide _scaleGuide = new GizmoScaleGuide();
        private IEnumerable<GameObject> _scaleGuideTargetObjects;
        [SerializeField]
        private ScaleGizmoLookAndFeel3D _lookAndFeel3D = new ScaleGizmoLookAndFeel3D();
        [SerializeField]
        private ScaleGizmoSettings3D _settings3D = new ScaleGizmoSettings3D();
        [SerializeField]
        private ScaleGizmoHotkeys _hotkeys = new ScaleGizmoHotkeys();
        [SerializeField]
        private bool _useSnapEnableHotkey = true;
        [SerializeField]
        private bool _useMultiAxisScaleModeHotkey;
        private ScaleGizmoLookAndFeel3D _sharedLookAndFeel3D;
        private ScaleGizmoSettings3D _sharedSettings3D;
        private ScaleGizmoHotkeys _sharedHotkeys;

        public GizmoMultiAxisScaleMode MultiAxisScaleMode => _multiAxisScaleMode;
        public ScaleGizmoLookAndFeel3D LookAndFeel3D { get => default; }
        public ScaleGizmoSettings3D Settings3D { get => default; }
        public ScaleGizmoHotkeys Hotkeys { get => default; }
        public ScaleGizmoHotkeys SharedHotkeys { get => default; set { } }

        public ScaleGizmoSettings3D SharedSettings3D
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

        public ScaleGizmoLookAndFeel3D SharedLookAndFeel3D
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

        public bool UseMultiAxisScaleModeHotkey
        {
            get
            {
                return _useMultiAxisScaleModeHotkey;
            }
            set
            {
                _useMultiAxisScaleModeHotkey = value;
            }
        }

        public ScaleGizmo() { }

        public float GetZoomFactor(Vector3 position) { return default; }
        public float GetZoomFactor(Vector3 position, Camera camera) { return default; }
        public bool OwnsHandle(int handleId) { return default; }
        public void SetAxesLinesHoverable(bool hoverable) { }

        public void SetSnapEnabled(bool isEnabled)
        {
            _unformScaleDrag.IsSnapEnabled = isEnabled;
            _axesSliders.SetSnapEnabled(isEnabled);
            _dblSliders.SetSnapEnabled(isEnabled);
        }

        public void SetMultiAxisScaleMode(GizmoMultiAxisScaleMode scaleMode) { }

        public void SetScaleGuideTargetObjects(IEnumerable<GameObject> targetObjects)
        {
            _scaleGuideTargetObjects = targetObjects;
        }

        public override void OnGizmoEnabled() { }
        public override void OnAttached() { }
        public override void OnGizmoUpdateBegin() { }
        public override void OnGizmoRender(Camera camera) { }
        public override void OnGizmoAttemptHandleDragBegin(int handleId) { }
        private void PlaceDblSlidersInSliderPlanes(Camera camera) { }
        private void SetupSharedLookAndFeel() { }
        private void SetupSharedSettings() { }
    }
}
