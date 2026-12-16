using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class GizmoLineSlider2DCollection
    {
        private List<GizmoLineSlider2D> _sliders = new List<GizmoLineSlider2D>();
        private Dictionary<int, GizmoLineSlider2D> _handleIdToSlider = new Dictionary<int, GizmoLineSlider2D>();

        public int Count { get => default; }
        public GizmoLineSlider2D this[int id] { get => default; }

        public GizmoLineSlider2DCollection() { }

        public bool Contains(GizmoLineSlider2D slider) { return default; }
        public bool Contains(int sliderHandleId) { return default; }
        public bool ContainsCapId(int capHandleId) { return default; }
        public void Add(GizmoLineSlider2D slider) { }
        public void Remove(GizmoLineSlider2D slider) { }
        public void Make2DHoverPriorityLowerThan(Priority priority) { }
        public void Make2DHoverPriorityHigherThan(Priority priority) { }
        public void SetSnapEnabled(bool isEnabled) { }
        public void SetVisible(bool visible) { }
        public void Set2DCapsVisible(bool visible) { }
        public void SetOffsetDragOrigin(Vector3 dragOrigin) { }
        public void Render(Camera camera) { }
    }
}
