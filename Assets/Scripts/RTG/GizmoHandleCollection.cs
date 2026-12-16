using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class GizmoHandleCollection
    {
        private Gizmo _gizmo;
        private List<IGizmoHandle> _handles = new List<IGizmoHandle>();
        private Dictionary<int, IGizmoHandle> _idToHandle = new Dictionary<int, IGizmoHandle>();

        public Gizmo Gizmo => _gizmo;
        public int Count { get => default; }
        public IGizmoHandle this[int index] { get => default; }

        public GizmoHandleCollection(Gizmo gizmo)
        {
            _gizmo = gizmo;
        }

        public void Clear() { }
        public IGizmoHandle GetHandleById(int handleId) { return default; }
        public bool Contains(IGizmoHandle handle) { return default; }
        public bool Contains(int handleId) { return default; }
        public void Add(IGizmoHandle handle) { }
        public void Remove(IGizmoHandle handle) { }
        public List<IGizmoHandle> GetAll() { return default; }
        public List<GizmoHandleHoverData> GetAllHandlesHoverData(Ray hoverRay) { return default; }
    }
}
