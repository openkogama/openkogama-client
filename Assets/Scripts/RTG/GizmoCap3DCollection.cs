using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class GizmoCap3DCollection
    {
        private List<GizmoCap3D> _caps = new List<GizmoCap3D>();
        private Dictionary<int, GizmoCap3D> _handleIdToCap = new Dictionary<int, GizmoCap3D>();

        public int Count { get => default; }
        public GizmoCap3D this[int id] { get => default; }

        public GizmoCap3DCollection() { }

        public bool Contains(GizmoCap3D cap) { return default; }
        public bool Contains(int capHandleId) { return default; }
        public void Add(GizmoCap3D cap) { }
        public void Remove(GizmoCap3D cap) { }
        public void ApplyZoomFactor(Camera camera) { }
        public void SetZoomFactorTransform(GizmoTransform zoomFactorTransform) { }
        public void Make3DHoverPriorityLowerThan(Priority priority) { }
        public void Make3DHoverPriorityHigherThan(Priority priority) { }
        public void SetVisible(bool visible) { }
        public List<GizmoCap3D> GetRenderSortedCaps(Camera renderCamera) { return default; }
    }
}
