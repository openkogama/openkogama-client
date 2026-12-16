using System;

namespace RTG
{
    public class GizmoBoxLineSlider2DController : GizmoLineSlider2DController
    {
        public GizmoBoxLineSlider2DController(GizmoLineSlider2DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.SliderHandle.Set2DShapeVisible(_data.SegmentIndex, false);
            _data.SliderHandle.Set2DShapeVisible(_data.QuadIndex, _data.Slider.IsVisible);
        }

        public override void UpdateEpsilons() { }
        public override void UpdateTransforms() { }
    }
}
