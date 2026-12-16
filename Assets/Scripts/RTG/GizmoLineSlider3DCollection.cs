using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RTG
{
    public class GizmoLineSlider3DCollection
    {
        private List<GizmoLineSlider3D> _sliders = new List<GizmoLineSlider3D>();
        private Dictionary<int, GizmoLineSlider3D> _handleIdToSlider = new Dictionary<int, GizmoLineSlider3D>();

        public int Count { get => default; }
        public GizmoLineSlider3D this[int id] { get => default; }

        public GizmoLineSlider3DCollection() { }

        public bool Contains(GizmoLineSlider3D slider) { return default; }
        public bool Contains(int sliderHandleId) { return default; }
        public bool ContainsCapId(int capHandleId) { return default; }
        public void Add(GizmoLineSlider3D slider) { }
        public void Remove(GizmoLineSlider3D slider) { }
        public void ApplyZoomFactor(Camera camera) { }
        public void SetZoomFactorTransform(GizmoTransform zoomFactorTransform) { }
        public void Make3DHoverPriorityLowerThan(Priority priority) { }
        public void Make3DHoverPriorityHigherThan(Priority priority) { }
        public void SetSnapEnabled(bool isEnabled) { }
        public void SetVisible(bool visible) { }
        public void Set3DCapsVisible(bool visible) { }
        public void SetDragChannel(GizmoDragChannel dragChannel) { }
        public void RegisterScalerHandle(int handleId, IEnumerable<int> scaleDragAxisIndices) { }
        public List<GizmoLineSlider3D> GetRenderSortedSliders(Camera renderCamera) { return default; }
    }
}
