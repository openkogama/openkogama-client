using System;

namespace RTG
{
    public class GizmoCirclePlaneSlider3DController : GizmoPlaneSlider3DController
    {
        public GizmoCirclePlaneSlider3DController(GizmoPlaneSlider3DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.QuadBorder.SetVisible(false);
            _data.SliderHandle.Set3DShapeVisible(_data.QuadIndex, false);
            _data.RATriangleBorder.SetVisible(false);
            _data.SliderHandle.Set3DShapeVisible(_data.RATriangleIndex, false);
            _data.CircleBorder.SetVisible(_data.Slider.IsBorderVisible);
            _data.SliderHandle.Set3DShapeVisible(_data.CircleIndex, _data.Slider.IsVisible);
        }

        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
