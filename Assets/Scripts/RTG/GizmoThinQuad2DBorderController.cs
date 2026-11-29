using System;

namespace RTG
{
    public class GizmoThinQuad2DBorderController : GizmoQuad2DBorderController
    {
        public GizmoThinQuad2DBorderController(GizmoQuad2DBorderControllerData data) : base(default(GizmoQuad2DBorderControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons() { }
        public override void UpdateTransforms() { }
    }
}
