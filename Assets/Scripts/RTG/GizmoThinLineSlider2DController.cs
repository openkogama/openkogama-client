using System;

namespace RTG
{
    public class GizmoThinLineSlider2DController : GizmoLineSlider2DController
    {
        public GizmoThinLineSlider2DController(GizmoLineSlider2DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.SliderHandle.Set2DShapeVisible(_data.QuadIndex, false);
            _data.SliderHandle.Set2DShapeVisible(_data.SegmentIndex, _data.Slider.IsVisible);
        }

        public override void UpdateEpsilons() { }
        public override void UpdateTransforms() { }
    }
}
