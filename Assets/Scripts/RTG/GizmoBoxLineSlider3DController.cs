using System;
using UnityEngine;

namespace RTG
{
    public class GizmoBoxLineSlider3DController : GizmoLineSlider3DController
    {
        public GizmoBoxLineSlider3DController(GizmoLineSlider3DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.SliderHandle.Set3DShapeVisible(_data.CylinderIndex, false);
            _data.SliderHandle.Set3DShapeVisible(_data.SegmentIndex, false);
            _data.SliderHandle.Set3DShapeVisible(_data.BoxIndex, _data.Slider.IsVisible);
        }

        public override void UpdateTransforms(float zoomFactor) { }
        public override void UpdateEpsilons(float zoomFactor) { }
        public override float GetRealSizeAlongDirection(Vector3 direction, float zoomFactor) { return default; }
    }
}
