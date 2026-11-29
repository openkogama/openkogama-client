using System;

namespace RTG
{
    public class GizmoThinCircle3DBorderController : GizmoCircle3DBorderController
    {
        public GizmoThinCircle3DBorderController(GizmoCircle3DBorderControllerData controllerData) { }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
