using System;

namespace RTG
{
    public class GizmoThickPolygon2DBorderController : GizmoPolygon2DBorderController
    {
        public GizmoThickPolygon2DBorderController(GizmoPolygon2DBorderControllerData data) : base(default(GizmoPolygon2DBorderControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons() { }
        public override void UpdateTransforms() { }
    }
}
