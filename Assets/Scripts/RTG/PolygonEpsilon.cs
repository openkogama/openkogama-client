using System;

namespace RTG
{
    public struct PolygonEpsilon
    {
        private float _areaEps;
        private float _extrudeEps;
        private float _wireEps;
        private float _thickWireEps;

        public float AreaEps { get => default; set { } }
        public float ExtrudeEps { get => default; set { } }
        public float WireEps { get => default; set { } }
        public float ThickWireEps { get => default; set { } }
    }
}
