using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class GizmoObjectVertexSnapDrag3D : GizmoDragSession
    {
        private IEnumerable<GameObject> _targetObjects;
        private Vector3 _snapPivot;
        private bool _isActive;
        private List<GameObject> _destinationObjects = new List<GameObject>();
        private GizmoObjectVertexSnapSettings _settings = new GizmoObjectVertexSnapSettings();
        private List<GameObject> _visibleObjectBuffer = new List<GameObject>();

        public override bool IsActive => _isActive;
        public override GizmoDragChannel DragChannel => GizmoDragChannel.Offset;
        public Vector3 SnapPivot { get => default; }
        public GizmoObjectVertexSnapSettings Settings { set { } }

        public GizmoObjectVertexSnapDrag3D() { }

        public void SetTargetObjects(IEnumerable<GameObject> targetObjects) { }
        public bool SelectSnapPivotPoint(Gizmo gizmo) { return default; }
        protected override bool DoBeginSession() { return default; }

        protected override bool DoUpdateSession()
        {
            GatherDestinationObjects();
            return true;
        }

        protected override void DoEndSession() { }
        protected override void CalculateDragValues() { }
        protected bool GetWorldPointClosestToInputDevice(Camera focusCamera, IEnumerable<GameObject> gameObjects, out Vector3 point) { point = default; return default; }
        protected bool CanUseObjectAsSnapDestination(GameObject gameObject) { return default; }
        private void GatherDestinationObjects() { }
    }
}
