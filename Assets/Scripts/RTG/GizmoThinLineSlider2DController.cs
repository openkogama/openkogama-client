using System;

namespace RTG
{
    public class GizmoThinLineSlider2DController : GizmoLineSlider2DController
    {
        public GizmoThinLineSlider2DController(GizmoLineSlider2DControllerData controllerData) : base(default(GizmoLineSlider2DControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons() { }
        public override void UpdateTransforms() { }
    }
}
