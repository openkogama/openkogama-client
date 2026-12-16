using System;

namespace RTG
{
    public class GizmoThinRATriangle3DBorderController : GizmoRATriangle3DBorderController
    {
        public GizmoThinRATriangle3DBorderController(GizmoRATriangle3DBorderControllerData controllerData) : base(default(GizmoRATriangle3DBorderControllerData)) { }

        public override void UpdateHandles()
        {
            _data.TargetHandle.Set3DShapeVisible(_data.BorderTriangleIndex, _data.Border.IsVisible);
        }

        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
