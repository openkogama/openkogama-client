using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public abstract class GizmoDragSession : IGizmoDragSession
    {
        private List<GizmoTransform> _targetTransforms = new List<GizmoTransform>();
        protected Vector3 _totalDragOffset;
        protected Quaternion _totalDragRotation = Quaternion.identity;
        protected Vector3 _totalDragScale = Vector3.one;
        protected Vector3 _relativeDragOffset;
        protected Quaternion _relativeDragRotation = Quaternion.identity;
        protected Vector3 _relativeDragScale = Vector3.one;

        public int NumTargetTransforms { get => default; }
        public Vector3 TotalDragOffset { get => default; }
        public Quaternion TotalDragRotation => _totalDragRotation;
        public Vector3 TotalDragScale { get => default; }
        public Vector3 RelativeDragOffset { get => default; }
        public Quaternion RelativeDragRotation => _relativeDragRotation;
        public Vector3 RelativeDragScale { get => default; }
        public abstract bool IsActive { get; }
        public abstract GizmoDragChannel DragChannel { get; }

        protected GizmoDragSession() { }

        public bool ContainsTargetTransform(GizmoTransform transform) { return default; }
        public void AddTargetTransform(GizmoTransform transform) { }
        public void RemoveTargetTransform(GizmoTransform transform) { }
        public bool Begin() { return default; }
        public bool Update() { return default; }
        public void End() { }
        protected abstract bool DoBeginSession();
        protected abstract bool DoUpdateSession();
        protected abstract void DoEndSession();
        protected abstract void CalculateDragValues();
        protected void ApplyDrag() { }
        protected virtual bool CanBegin() { return default; }
        protected virtual void OnSessionBegin() { }
        protected virtual void OnSessionEnd() { }
    }
}
