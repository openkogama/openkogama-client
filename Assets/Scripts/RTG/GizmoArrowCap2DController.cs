using System;
using UnityEngine;

namespace RTG
{
    public class GizmoArrowCap2DController : GizmoCap2DController
    {
        public GizmoArrowCap2DController(GizmoCap2DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.CapHandle.Set2DShapeVisible(_data.CircleIndex, false);
            _data.CapHandle.Set2DShapeVisible(_data.QuadIndex, false);
            _data.CapHandle.Set2DShapeVisible(_data.ArrowIndex, _data.Cap.IsVisible);
        }

        public override void UpdateTransforms() { }
        public override void CapSlider2D(Vector2 sliderDirection, Vector2 sliderEndPt) { }
        public override void CapSlider2DInvert(Vector2 sliderDirection, Vector2 sliderEndPt) { }
        public override float GetSliderAlignedRealLength() { return default; }
    }
}
