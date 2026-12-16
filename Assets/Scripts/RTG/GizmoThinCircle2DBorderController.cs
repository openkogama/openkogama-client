using System;

namespace RTG
{
    public class GizmoThinCircle2DBorderController : GizmoCircle2DBorderController
    {
        public GizmoThinCircle2DBorderController(GizmoCircle2DBorderControllerData data) : base(default(GizmoCircle2DBorderControllerData)) { }

        public override void UpdateHandles()
        {
            _data.TargetHandle.Set2DShapeVisible(_data.BorderCircleIndex, _data.Border.IsVisible);
        }

        public override void UpdateEpsilons() { }
        public override void UpdateTransforms() { }
    }
}
