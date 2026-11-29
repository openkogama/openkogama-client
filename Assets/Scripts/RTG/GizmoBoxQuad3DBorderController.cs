using System;

namespace RTG
{
    public class GizmoBoxQuad3DBorderController : GizmoQuad3DBorderController
    {
        public GizmoBoxQuad3DBorderController(GizmoQuad3DBorderControllerData data) : base(default(GizmoQuad3DBorderControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
