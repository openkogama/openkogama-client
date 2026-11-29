using System;

namespace RTG
{
    public class GizmoThinRATriangle3DBorderController : GizmoRATriangle3DBorderController
    {
        public GizmoThinRATriangle3DBorderController(GizmoRATriangle3DBorderControllerData controllerData) { }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
