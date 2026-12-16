using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class GizmoCap2DCollection
    {
        private List<GizmoCap2D> _caps = new List<GizmoCap2D>();
        private Dictionary<int, GizmoCap2D> _handleIdToCap = new Dictionary<int, GizmoCap2D>();

        public int Count { get => default; }
        public GizmoCap2D this[int id] { get => default; }

        public GizmoCap2DCollection() { }

        public bool Contains(GizmoCap2D cap) { return default; }
        public bool Contains(int capHandleId) { return default; }
        public void Add(GizmoCap2D cap) { }
        public void Remove(GizmoCap2D cap) { }
        public void Make2DHoverPriorityLowerThan(Priority priority) { }
        public void Make2DHoverPriorityHigherThan(Priority priority) { }
        public void SetVisible(bool visible) { }
        public void SetHoverable(bool hoverable) { }
        public void SetDragSession(IGizmoDragSession dragSession) { }
        public void Render(Camera camera) { }
    }
}
