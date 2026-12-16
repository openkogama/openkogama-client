using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class Gizmo
    {
        private bool _isEnabled = true;
        private GizmoHandleCollection _handles;
        private GizmoBehaviourCollection _behaviours = new GizmoBehaviourCollection();
        private GizmoHoverInfo _hoverInfo;
        private GizmoDragInfo _dragInfo;
        private IGizmoHandle _hoveredHandle;
        private Priority _genericHoverPriority = new Priority();
        private Priority _hoverPriority3D = new Priority();
        private Priority _hoverPriority2D = new Priority();
        private IGizmoDragSession _activeDragSession;
        private GizmoTransform _transform = new GizmoTransform();
        [NonSerialized]
        private MoveGizmo _moveGizmo;
        [NonSerialized]
        private RotationGizmo _rotationGizmo;
        [NonSerialized]
        private ScaleGizmo _scaleGizmo;
        [NonSerialized]
        private UniversalGizmo _universalGizmo;
        [NonSerialized]
        private ObjectTransformGizmo _objectTransformGizmo;

        public static int InputDeviceDragButtonIndex => 0;
        public int NumHandles { get => default; }
        public Camera FocusCamera { get => default; }
        public bool IsEnabled => _isEnabled;
        public Priority GenericHoverPriority => _genericHoverPriority;
        public Priority HoverPriority3D => _hoverPriority3D;
        public Priority HoverPriority2D => _hoverPriority2D;
        public GizmoTransform Transform => _transform;
        public GizmoHoverInfo HoverInfo { get => default; }
        public bool IsHovered { get => default; }
        public int HoverHandleId { get => default; }
        public GizmoDimension HoverHandleDimension { get => default; }
        public Vector3 HoverPoint { get => default; }
        public GizmoDragInfo DragInfo { get => default; }
        public bool IsDragged { get => default; }
        public GizmoDragChannel ActiveDragChannel { get => default; }
        public int DragHandleId { get => default; }
        public Vector3 DragBeginPoint { get => default; }
        public GizmoDimension DragHandleDimension { get => default; }
        public Vector3 TotalDragOffset { get => default; }
        public Quaternion TotalDragRotation { get => default; }
        public Vector3 TotalDragScale { get => default; }
        public Vector3 RelativeDragOffset { get => default; }
        public Quaternion RelativeDragRotation { get => default; }
        public Vector3 RelativeDragScale { get => default; }
        public MoveGizmo MoveGizmo => _moveGizmo;
        public RotationGizmo RotationGizmo => _rotationGizmo;
        public ScaleGizmo ScaleGizmo => _scaleGizmo;
        public UniversalGizmo UniversalGizmo => _universalGizmo;
        public ObjectTransformGizmo ObjectTransformGizmo => _objectTransformGizmo;

        public event GizmoPostEnabledHandler PostEnabled;
        public event GizmoPostDisabledHandler PostDisabled;
        public event GizmoPreUpdateBeginHandler PreUpdateBegin;
        public event GizmoPostUpdateEndHandler PostUpdateEnd;
        public event GizmoPreHoverEnterHandler PreHoverEnter;
        public event GizmoPostHoverEnterHandler PostHoverEnter;
        public event GizmoPreHoverExitHandler PreHoverExit;
        public event GizmoPostHoverExitHandler PostHoverExit;
        public event GizmoPreDragBeginHandler PreDragBegin;
        public event GizmoPostDragBeginHandler PostDragBegin;
        public event GizmoPreDragEndHandler PreDragEnd;
        public event GizmoPostDragEndHandler PostDragEnd;
        public event GizmoPreDragUpdateHandler PreDragUpdate;
        public event GizmoPostDragUpdateHandler PostDragUpdate;
        public event GizmoPreHandlePickedHandler PreHandlePicked;
        public event GizmoPostHandlePickedHandler PostHandlePicked;
        public event GizmoPreDragBeginAttemptHandler PreDragBeginAttempt;
        public event GizmoPostDragBeginAttemptHandler PostDragBeginAttempt;
        public event GizmoOffsetDragAxisModifyHandler OffsetDragAxisModify;

        public Gizmo()
        {
            _handles = new GizmoHandleCollection(this);
        }

        public Camera GetWorkCamera() { return default; }
        public GizmoHandle CreateHandle(int id) { return default; }
        public void SetEnabled(bool enabled) { }
        public BehaviourType AddBehaviour<BehaviourType>() where BehaviourType : class, IGizmoBehaviour, new() { return default; }
        public bool AddBehaviour(IGizmoBehaviour behaviour) { return default; }
        public bool RemoveBehaviour(IGizmoBehaviour behaviour) { return default; }
        public List<BehaviourType> GetBehavioursOfType<BehaviourType>() where BehaviourType : class, IGizmoBehaviour { return default; }
        public BehaviourType GetFirstBehaviourOfType<BehaviourType>() where BehaviourType : class, IGizmoBehaviour { return default; }
        public IGizmoBehaviour GetFirstBehaviourOfType(System.Type behaviourType) { return default; }
        public List<GizmoHandleHoverData> GetAllHandlesHoverData(Ray hoverRay) { return default; }
        public IGizmoHandle GetHandleById_SystemCall(int handleId) { return default; }
        public void OnGUI_SystemCall() { }
        public void OnUpdateBegin_SystemCall() { }
        public void OnUpdateEnd_SystemCall() { }
        public void UpdateHandleHoverInfo_SystemCall(GizmoHoverInfo hoverInfo) { }
        public void Render_SystemCall(Camera camera, Plane[] worldFrustumPlanes) { }
        public void HandleInputDeviceEvents_SystemCall() { }
        private void OnInputDevicePickButtonDown() { }
        private void OnInputDevicePickButtonUp() { }
        private void EndDragSession() { }
        private void OnInputDeviceMoved() { }
        private void TryActivateDragSession() { }
    }
}
