using System;
using UnityEngine;

namespace RTG
{
    public class GizmoPyramidCap3DController : GizmoCap3DController
    {
        public GizmoPyramidCap3DController(GizmoCap3DControllerData controllerData)
            : base(controllerData)
        {
        }

        public override void UpdateHandles()
        {
            _data.CapHandle.Set3DShapeVisible(_data.ConeIndex, false);
            _data.CapHandle.Set3DShapeVisible(_data.TrPrismIndex, false);
            _data.CapHandle.Set3DShapeVisible(_data.BoxIndex, false);
            _data.CapHandle.Set3DShapeVisible(_data.SphereIndex, false);
            _data.CapHandle.Set3DShapeVisible(_data.PyramidIndex, _data.Cap.IsVisible);
        }

        public override void UpdateTransforms(float zoomFactor) { }
        public override void CapSlider3D(Vector3 sliderDirection, Vector3 sliderEndPt, float zoomFactor) { }
        public override void CapSlider3DInvert(Vector3 sliderDirection, Vector3 sliderEndPt, float zoomFactor) { }

        public override float GetSliderAlignedRealLength(float zoomFactor)
        {
            return _data.Cap.GetRealPyramidHeight(zoomFactor);
        }
    }
}
