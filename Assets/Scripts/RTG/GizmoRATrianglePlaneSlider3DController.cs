using System;

namespace RTG
{
    public class GizmoRATrianglePlaneSlider3DController : GizmoPlaneSlider3DController
    {
        public GizmoRATrianglePlaneSlider3DController(GizmoPlaneSlider3DControllerData controllerData) : base(default(GizmoPlaneSlider3DControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
