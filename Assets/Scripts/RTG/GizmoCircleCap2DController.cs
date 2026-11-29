using System;
using UnityEngine;

namespace RTG
{
    public class GizmoCircleCap2DController : GizmoCap2DController
    {
        public GizmoCircleCap2DController(GizmoCap2DControllerData controllerData) : base(default(GizmoCap2DControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateTransforms() { }
        public override void CapSlider2D(Vector2 sliderDirection, Vector2 sliderEndPt) { }
        public override void CapSlider2DInvert(Vector2 sliderDirection, Vector2 sliderEndPt) { }
        public override float GetSliderAlignedRealLength() { return default; }
    }
}
