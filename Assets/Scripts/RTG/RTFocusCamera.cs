using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RTFocusCamera : MonoSingleton<RTG.RTFocusCamera>
    {
        [SerializeField]
        private Camera _targetCamera;
        private Transform _targetTransform;
        [SerializeField]
        private float _fieldOfView;
        private WorldTransformSnapshot _worldTransformSnapshot;
        private CameraPrjSwitchTransition _prjSwitchTranstion;
        private bool _isDoingFocus;
        private IEnumerator _focusCrtn;
        private bool _isDoingRotationSwitch;
        private IEnumerator _genricCamTransformCrtn;
        private bool _isObjectVisibilityDirty;
        private List<GameObject> _visibleObjects;
        private float _focusPointOffset;
        private Vector3 _lastFocusPoint;
        private bool[] _moveDirFlags;
        private float _currentAcceleration;
        [SerializeField]
        private CameraSettings _settings;
        [SerializeField]
        private CameraMoveSettings _moveSettings;
        [SerializeField]
        private CameraPanSettings _panSettings;
        [SerializeField]
        private CameraLookAroundSettings _lookAroundSettings;
        [SerializeField]
        private CameraOrbitSettings _orbitSettings;
        [SerializeField]
        private CameraZoomSettings _zoomSettings;
        [SerializeField]
        private CameraFocusSettings _focusSettings;
        [SerializeField]
        private CameraRotationSwitchSettings _rotationSwitchSettings;
        [SerializeField]
        private CameraProjectionSwitchSettings _projectionSwitchSettings;
        [SerializeField]
        private CameraHotkeys _hotkeys;

        public Camera TargetCamera => _targetCamera;
        public bool IsDoingProjectionSwitch { get => default; }
        public CameraPrjSwitchTransition.Type PrjSwitchTransitionType => _prjSwitchTranstion.TransitionType;
        public bool IsDoingRotationSwitch => _isDoingRotationSwitch;
        public float PrjSwitchProgress => _prjSwitchTranstion.Progress;
        public float PrjSwitchDurationInSeconds => _projectionSwitchSettings.TransitionDurationInSeconds;
        public bool IsDoingFocus => _isDoingFocus;
        public Vector3 WorldPosition { get => default; set { } }
        public Quaternion WorldRotation { get => default; set { } }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public bool IsMovingForward { get => default; }
        public bool IsMovingBackwards { get => default; }
        public bool IsMovingLeft { get => default; }
        public bool IsMovingRight { get => default; }
        public bool IsMovingUp { get => default; }
        public bool IsMovingDown { get => default; }
        public CameraSettings Settings => _settings;
        public CameraMoveSettings MoveSettings => _moveSettings;
        public CameraPanSettings PanSettings => _panSettings;
        public CameraLookAroundSettings LookAroundSettings => _lookAroundSettings;
        public CameraOrbitSettings OrbitSettings => _orbitSettings;
        public CameraZoomSettings ZoomSettings => _zoomSettings;
        public CameraFocusSettings FocusSettings => _focusSettings;
        public CameraRotationSwitchSettings RotationSwitchSettings => _rotationSwitchSettings;
        public CameraProjectionSwitchSettings ProjectionSwitchSettings => _projectionSwitchSettings;
        public CameraHotkeys Hotkeys => _hotkeys;

        public event CameraProjectionSwitchBeginHandler PrjSwitchTransitionBegin;
        public event CameraProjectionSwitchUpdateHandler PrjSwitchTransitionUpdate;
        public event CameraProjectionSwitchBeginHandler PrjSwitchTransitionEnd;
        public event CameraCanProcessInputHandler CanProcessInput;
        public event CameraCanUseScrollWheelHandler CanUseScrollWheel;

        private enum MoveDirection
        {
            Left = 0,
            Right = 1,
            Up = 2,
            Down = 3,
            Forward = 4,
            Backwards = 5
        }

        public RTFocusCamera() { }

        public bool IsViewportHoveredByDevice() { return default; }

        public void SetTargetCamera(Camera camera)
        {
            if (camera == null || (Application.isPlaying && (_isDoingFocus || _prjSwitchTranstion.TransitionType != CameraPrjSwitchTransition.Type.None || _isDoingRotationSwitch)))
            {
                return;
            }
            _targetCamera = camera;
            _targetTransform = camera.transform;
            _fieldOfView = _targetCamera.fieldOfView;
            SetFocusPoint(GetFocusPoint());
            AdjustOrthoSizeForFocusPt();
            _isObjectVisibilityDirty = true;
        }

        public void SetFieldOfView(float fov) { }

        public void SetObjectVisibilityDirty()
        {
            _isObjectVisibilityDirty = true;
        }

        public void GetVisibleObjects(List<GameObject> visibleObjects) { }
        public void PerformRotationSwitch(Quaternion targetRotation) { }
        public void PerformProjectionSwitch() { }
        public void Focus(List<GameObject> gameObjects) { }
        public void Focus(AABB focusAABB) { }
        public void Update_SystemCall() { }

        private void Awake()
        {
            if (_targetCamera == null)
            {
                Debug.Break();
                Debug.LogError("RTCamera: No target camera was specified.");
                return;
            }
            SetTargetCamera(_targetCamera);
            _worldTransformSnapshot.Snaphot(_targetTransform);
            _prjSwitchTranstion.TransitionBegin += OnPrjSwitchTransitionBegin;
            _prjSwitchTranstion.TransitionUpdate += OnPrjSwitchTransitionUpate;
            _prjSwitchTranstion.TransitionEnd += OnPrjSwitchTransitionEnd;
        }

        private void Start()
        {
            _lastFocusPoint = GetFocusPoint();
            SetFocusPoint(_lastFocusPoint);
            AdjustOrthoSizeForFocusPt();
        }

        private void HandleMouseAndKeyboardInput() { }
        private bool CanUseMouseScrollWheel() { return default; }
        private bool CanCameraProcessInput() { return default; }
        private void Zoom(float zoomAmount) { }

        private Vector3 GetFocusPoint()
        {
            return _targetTransform.position + _targetTransform.forward * _focusPointOffset;
        }

        private float CalculateScrollZoomAmount(float deviceScroll) { return default; }
        private void Pan(Vector2 panAmount) { }
        public void LookAround(float degreesLocalX, float degreesWorldY) { }
        private void Orbit(float degreesLocalX, float degreesWorldY) { }
        private void PerformInstantFocus(CameraFocus.Data focusData) { }
        private void PerformInstantProjectionSwitch() { }
        private Vector2 CalculateLookAroundRotation(float deviceAxisX, float deviceAxisY) { return default; }
        private Vector2 CalculateOrbitRotation(float deviceAxisX, float deviceAxisY) { return default; }
        private Vector2 CalculatePanAmount(float deviceAxisX, float deviceAxisY) { return default; }
        private void StopCamTransform() { }
        private void StopFocus() { }

        private void SetFocusPoint(Vector3 focusPoint)
        {
            _focusPointOffset = (focusPoint - _targetTransform.position).magnitude;
        }

        private void AdjustOrthoSizeForFocusPt()
        {
            _targetCamera.orthographicSize = Mathf.Max(0.0001f, _targetCamera.GetFrustumHeightFromDistance(_focusPointOffset) * 0.5f);
        }

        private IEnumerator DoSmoothPan(float deviceAxisX, float deviceAxisY) { return default; }
        private IEnumerator DoSmoothLookAround(float deviceAxisX, float deviceAxisY) { return default; }
        private IEnumerator DoSmoothOrbit(float deviceAxisX, float deviceAxisY) { return default; }
        private IEnumerator DoSmoothZoom(float deviceScroll) { return default; }
        private IEnumerator DoConstantRotationSwitch(Quaternion targetRotation) { return default; }
        private IEnumerator DoSmoothRotationSwitch(Quaternion targetRotation) { return default; }
        private IEnumerator DoConstantFocus(CameraFocus.Data focusData) { return default; }
        private IEnumerator DoSmoothFocus(CameraFocus.Data focusData) { return default; }
        private void OnPrjSwitchTransitionBegin(CameraPrjSwitchTransition.Type transitionType) { }
        private void OnPrjSwitchTransitionUpate(CameraPrjSwitchTransition.Type transitionType) { }
        private void OnPrjSwitchTransitionEnd(CameraPrjSwitchTransition.Type transitionType) { }
    }
}
