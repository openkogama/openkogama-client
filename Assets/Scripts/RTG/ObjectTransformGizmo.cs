using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ObjectTransformGizmo : GizmoBehaviour
    {
        private TargetObjectMode _targetObjectMode;
        private Channels _transformChannelFlags;
        private IEnumerable<GameObject> _targetObjects;
        private GameObject _targetPivotObject;
        private List<LocalTransformSnapshot> _preTransformSnapshots;
        private List<GameObject> _transformableParents;
        private AABB _targetGroupAABBOnDragBegin;
        private GizmoSpace _transformSpace;
        private bool _isTransformSpacePermanent;
        private GizmoObjectTransformPivot _transformPivot;
        private bool _isTransformPivotPermanent;
        private bool _scaleConstraintEnabled;
        private Vector3 _minPositiveScale;
        private Vector3 _customWorldPivot;
        private Dictionary<GameObject, Vector3> _objectToCustomLocalPivot = new Dictionary<GameObject, Vector3>();
        private Dictionary<GameObject, ObjectRestrictions> _objectToRestrictions = new Dictionary<GameObject, ObjectRestrictions>();
        [SerializeField]
        private ObjectTransformGizmoSettings _settings = new ObjectTransformGizmoSettings();
        private ObjectTransformGizmoSettings _sharedSettings;

        public GizmoObjectTransformPivot TransformPivot => _transformPivot;
        public bool IsTransformPivotPermanent => _isTransformPivotPermanent;
        public GizmoSpace TransformSpace => _transformSpace;
        public bool IsTransformSpacePermanent => _isTransformSpacePermanent;
        public Channels TransformChannelFlags => _transformChannelFlags;
        public bool CanAffectPosition { get => default; }
        public bool CanAffectRotation { get => default; }
        public bool CanAffectScale { get => default; }
        public Vector3 CustomWorldPivot { get => default; }

        public bool ScaleConstraintEnabled
        {
            get
            {
                return _scaleConstraintEnabled;
            }
            set
            {
                _scaleConstraintEnabled = value;
            }
        }

        public Vector3 MinPositiveScale { get => default; set { } }
        public ObjectTransformGizmoSettings Settings { get => default; }

        public ObjectTransformGizmoSettings SharedSettings
        {
            get
            {
                return _sharedSettings;
            }
            set
            {
                _sharedSettings = value;
            }
        }

        public class ObjectRestrictions
        {
            private bool[] _moveAxesMask = new bool[3];
            private bool[] _scaleAxesMask = new bool[3];
            private HashSet<int> _handleMask = new HashSet<int>();

            public ObjectRestrictions() { }

            public bool CanMoveAlongAllAxes() { return default; }
            public bool CanScaleAlongAllAxes() { return default; }
            public bool CanMoveAlongAxis(int axisIndex) { return default; }
            public bool CanScaleAlongAxis(int axisIndex) { return default; }
            public void SetCanMoveAlongAxis(int axisIndex, bool canMove) { }
            public void SetCanScaleAlongAxis(int axisIndex, bool canScale) { }
            public bool IsAffectedByHandle(int handleId) { return default; }
            public void SetIsAffectedByHandle(int handleId, bool isAffected) { }
            public Vector3 AdjustMoveVector(Vector3 moveVector) { return default; }
            public Vector3 AdjustScaleVector(Vector3 scaleVector) { return default; }
        }

        [Flags]
        public enum Channels
        {
            None = 0,
            Position = 1,
            Rotation = 2,
            Scale = 4,
            All = 7
        }

        private enum TargetObjectMode
        {
            Multiple = 0,
            Single = 1
        }

        public ObjectTransformGizmo() { }

        public override void OnAttached() { }
        public override void OnDetached() { }

        public void MakeTransformSpacePermanent()
        {
            _isTransformSpacePermanent = true;
        }

        public void MakeTransformPivotPermanent()
        {
            _isTransformPivotPermanent = true;
        }

        public bool ContainsRestrictionsForObject(GameObject targetObject) { return default; }
        public void RegisterObjectRestrictions(GameObject targetObject, ObjectRestrictions restrictions) { }
        public void RegisterObjectRestrictions(List<GameObject> targetObjects, ObjectRestrictions restrictions) { }
        public void UnregisterObjectRestrictions(GameObject targetObject) { }
        public ObjectRestrictions GetObjectRestrictions(GameObject targetObject) { return default; }
        public void SetTransformChannelFlags(Channels flags) { }
        public void SetCanAffectPosition(bool affectPosition) { }
        public void SetCanAffectRotation(bool affectRotation) { }
        public void SetCanAffectScale(bool affectScale) { }
        public void SetTargetPivotObject(GameObject targetPivotObject) { }
        public void SetTargetObjects(IEnumerable<GameObject> targetObjects) { }
        public void SetTargetObject(GameObject targetObject) { }
        public void SetTransformPivot(GizmoObjectTransformPivot transformPivot) { }
        public void SetCustomWorldPivot(Vector3 pivot) { }
        public void SetObjectCustomLocalPivot(GameObject gameObj, Vector3 pivot) { }
        public Vector3 GetObjectCustomLocalPivot(GameObject gameObj) { return default; }
        public void SetTransformSpace(GizmoSpace transformSpace) { }
        public AABB GetTargetObjectGroupWorldAABB() { return default; }
        public int GetNumTransformableParentObjects() { return default; }
        public void RefreshPosition() { }
        public void RefreshRotation() { }

        public void RefreshPositionAndRotation()
        {
            RefreshPosition();
            RefreshRotation();
        }

        public override void OnGizmoDragBegin(int handleId) { }
        public override void OnGizmoDragUpdate(int handleId) { }
        public override void OnGizmoDragEnd(int handleId) { }
        private List<GameObject> GetTransformableParentObjects() { return default; }
        private void OnUndoRedoEnd(IUndoRedoAction action) { }
        private void MoveObjects(Vector3 moveVector) { }
        private void MoveObject(GameObject gameObject, Vector3 moveVector) { }
        private void RotateObjects(Quaternion rotation) { }
        private void RotateObject(GameObject gameObject, Quaternion rotation, Vector3 rotationPivot) { }
        private void ScaleObjects() { }
        private void ScaleObject(GameObject gameObject, Vector3 scalePivot) { }
        private ObjectBounds.QueryConfig GetObjectBoundsQConfig() { return default; }
    }
}
