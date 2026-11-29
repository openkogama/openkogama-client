using System;

namespace RTG
{
    public struct SegmentEpsilon
    {
        private float _raycastEps;
        private float _ptOnSegmentEps;

        public float RaycastEps { get => default; set { } }
        public float PtOnSegmentEps { get => default; set { } }
    }
}
