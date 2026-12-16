using System;
using UnityEngine;

namespace RTG
{
    public class GizmoQuadPlaneSlider2DController : GizmoPlaneSlider2DController
    {
        public GizmoQuadPlaneSlider2DController(GizmoPlaneSlider2DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.CircleBorder.SetVisible(false);
            _data.SliderHandle.Set2DShapeVisible(_data.CircleIndex, false);
            _data.PolygonBorder.SetVisible(false);
            _data.SliderHandle.Set2DShapeVisible(_data.PolygonIndex, false);
            _data.QuadBorder.SetVisible(_data.Slider.IsBorderVisible);
            _data.SliderHandle.Set2DShapeVisible(_data.QuadIndex, _data.Slider.IsVisible);
        }

        public override void UpdateEpsilons() { }
        public override void UpdateTransforms() { }
        public override Vector2 GetRealExtentPoint(Shape2DExtentPoint extentPt) { return default; }
    }
}
