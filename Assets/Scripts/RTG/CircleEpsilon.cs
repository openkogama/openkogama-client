using System;

namespace RTG
{
    public struct CircleEpsilon
    {
        private float _radiusEps;
        private float _extrudeEps;
        private float _wireEps;

        public float RadiusEps { get => default; set { } }
        public float ExtrudeEps { get => default; set { } }
        public float WireEps { get => default; set { } }
    }
}
