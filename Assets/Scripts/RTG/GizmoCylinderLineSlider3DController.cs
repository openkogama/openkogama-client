using System;
using UnityEngine;

namespace RTG
{
    public class GizmoCylinderLineSlider3DController : GizmoLineSlider3DController
    {
        public GizmoCylinderLineSlider3DController(GizmoLineSlider3DControllerData controllerData) : base(default(GizmoLineSlider3DControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateTransforms(float zoomFactor) { }
        public override void UpdateEpsilons(float zoomFactor) { }
        public override float GetRealSizeAlongDirection(Vector3 direction, float zoomFactor) { return default; }
    }
}
