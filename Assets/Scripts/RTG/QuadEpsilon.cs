using System;
using UnityEngine;

namespace RTG
{
    public struct QuadEpsilon
    {
        private Vector2 _sizeEps;
        private float _extrudeEps;
        private float _wireEps;

        public Vector2 SizeEps { get => default; set { } }
        public float WidthEps { get => default; set { } }
        public float HeightEps { get => default; set { } }
        public float ExtrudeEps { get => default; set { } }
        public float WireEps { get => default; set { } }
    }
}
