using System;

namespace RTG
{
    public class GizmoRATrianglePlaneSlider3DController : GizmoPlaneSlider3DController
    {
        public GizmoRATrianglePlaneSlider3DController(GizmoPlaneSlider3DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.QuadBorder.SetVisible(false);
            _data.SliderHandle.Set3DShapeVisible(_data.QuadIndex, false);
            _data.CircleBorder.SetVisible(false);
            _data.SliderHandle.Set3DShapeVisible(_data.CircleIndex, false);
            _data.RATriangleBorder.SetVisible(_data.Slider.IsBorderVisible);
            _data.SliderHandle.Set3DShapeVisible(_data.RATriangleIndex, _data.Slider.IsVisible);
        }

        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
