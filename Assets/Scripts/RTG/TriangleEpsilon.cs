using System;

namespace RTG
{
    public struct TriangleEpsilon
    {
        private float _areaEps;
        private float _extrudeEps;
        private float _wireEps;

        public float AreaEps { get => default; set { } }
        public float ExtrudeEps { get => default; set { } }
        public float WireEps { get => default; set { } }
    }
}
