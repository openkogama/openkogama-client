using System;

namespace RTG
{
    public class GizmoThinQuad3DBorderController : GizmoQuad3DBorderController
    {
        public GizmoThinQuad3DBorderController(GizmoQuad3DBorderControllerData data)
            : base(data)
        {
        }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
