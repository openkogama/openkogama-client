using System;

namespace RTG
{
    public class GizmoThinCircle3DBorderController : GizmoCircle3DBorderController
    {
        public GizmoThinCircle3DBorderController(GizmoCircle3DBorderControllerData controllerData) : base(default(GizmoCircle3DBorderControllerData)) { }

        public override void UpdateHandles()
        {
            _data.TargetHandle.Set3DShapeVisible(_data.BorderTorusIndex, false);
            _data.TargetHandle.Set3DShapeVisible(_data.BorderCylTorusIndex, false);
            _data.TargetHandle.Set3DShapeVisible(_data.BorderCircleIndex, _data.Border.IsVisible);
        }

        public override void UpdateEpsilons(float zoomFactor) { }
        public override void UpdateTransforms(float zoomFactor) { }
    }
}
