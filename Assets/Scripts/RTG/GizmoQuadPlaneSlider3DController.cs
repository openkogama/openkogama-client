using System;

namespace RTG
{
    public class GizmoQuadPlaneSlider3DController : GizmoPlaneSlider3DController
    {
        public GizmoQuadPlaneSlider3DController(GizmoPlaneSlider3DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.RATriangleBorder.SetVisible(false);
            _data.SliderHandle.Set3DShapeVisible(_data.RATriangleIndex, false);
            _data.CircleBorder.SetVisible(false);
            _data.SliderHandle.Set3DShapeVisible(_data.CircleIndex, false);
            _data.QuadBorder.SetVisible(_data.Slider.IsBorderVisible);
            _data.SliderHandle.Set3DShapeVisible(_data.QuadIndex, _data.Slider.IsVisible);
        }

        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
