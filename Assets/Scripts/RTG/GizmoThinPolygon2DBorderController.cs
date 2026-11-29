using System;

namespace RTG
{
    public class GizmoThinPolygon2DBorderController : GizmoPolygon2DBorderController
    {
        public GizmoThinPolygon2DBorderController(GizmoPolygon2DBorderControllerData data) : base(default(GizmoPolygon2DBorderControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateEpsilons() { }
        public override void UpdateTransforms() { }
    }
}
