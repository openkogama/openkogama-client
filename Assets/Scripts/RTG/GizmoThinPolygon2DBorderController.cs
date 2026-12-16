using System;

namespace RTG
{
    public class GizmoThinPolygon2DBorderController : GizmoPolygon2DBorderController
    {
        public GizmoThinPolygon2DBorderController(GizmoPolygon2DBorderControllerData data) : base(default(GizmoPolygon2DBorderControllerData)) { }

        public override void UpdateHandles()
        {
            _data.TargetHandle.Set2DShapeVisible(_data.ThickBorderPolygonIndex, false);
            _data.TargetHandle.Set2DShapeVisible(_data.BorderPolygonIndex, _data.Border.IsVisible);
        }

        public override void UpdateEpsilons() { }

        public override void UpdateTransforms()
        {
            _data.BorderPolygon.CopyPoints(_data.TargetPolygon);
        }
    }
}
