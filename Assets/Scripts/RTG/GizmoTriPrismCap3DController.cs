using System;
using UnityEngine;

namespace RTG
{
    public class GizmoTriPrismCap3DController : GizmoCap3DController
    {
        public GizmoTriPrismCap3DController(GizmoCap3DControllerData controllerData) : base(default(GizmoCap3DControllerData)) { }

        public override void UpdateHandles() { }
        public override void UpdateTransforms(float zoomFactor) { }
        public override void CapSlider3D(Vector3 sliderDirection, Vector3 sliderEndPt, float zoomFactor) { }
        public override void CapSlider3DInvert(Vector3 sliderDirection, Vector3 sliderEndPt, float zoomFactor) { }
        public override float GetSliderAlignedRealLength(float zoomFactor) { return default; }
    }
}
