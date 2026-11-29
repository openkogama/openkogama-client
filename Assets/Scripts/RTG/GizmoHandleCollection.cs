using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class GizmoHandleCollection
    {
        private Gizmo _gizmo;
        private List<IGizmoHandle> _handles;
        private Dictionary<int, IGizmoHandle> _idToHandle;

        public Gizmo Gizmo { get => default; }
        public int Count { get => default; }
        public IGizmoHandle this[int index] { get => default; }

        public GizmoHandleCollection(Gizmo gizmo) { }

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
