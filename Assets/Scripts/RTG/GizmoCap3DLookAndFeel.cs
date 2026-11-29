using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoCap3DLookAndFeel
    {
        [SerializeField]
        private GizmoCap3DType _capType;
        [SerializeField]
        private GizmoFillMode3D _fillMode;
        [SerializeField]
        private GizmoShadeMode _shadeMode;
        [SerializeField]
        private float _scale;
        [SerializeField]
        private bool _useZoomFactor;
        [SerializeField]
        private float _coneHeight;
        [SerializeField]
        private float _coneRadius;
        [SerializeField]
        private float _pyramidHeight;
        [SerializeField]
        private float _pyramidWidth;
        [SerializeField]
        private float _pyramidDepth;
        [SerializeField]
        private float _boxWidth;
        [SerializeField]
        private float _boxHeight;
        [SerializeField]
        private float _boxDepth;
        [SerializeField]
        private float _sphereRadius;
        [SerializeField]
        private float _trPrismWidth;
        [SerializeField]
        private float _trPrismHeight;
        [SerializeField]
        private float _trPrismDepth;
        [SerializeField]
        private bool _isSphereBorderVisible;
        [SerializeField]
        private Color _sphereBorderColor;
        [SerializeField]
        private int _numSphereBorderPoints;
        [SerializeField]
        private Color _color;
        [SerializeField]
        private Color _hoveredColor;

        public GizmoCap3DType CapType { get => default; set { } }
        public GizmoFillMode3D FillMode { get => default; set { } }
        public GizmoShadeMode ShadeMode { get => default; set { } }
        public float Scale { get => default; set { } }
        public bool UseZoomFactor { get => default; set { } }
        public float ConeHeight { get => default; set { } }
        public float ConeRadius { get => default; set { } }
        public float PyramidHeight { get => default; set { } }
        public float PyramidWidth { get => default; set { } }
        public float PyramidDepth { get => default; set { } }
        public float BoxWidth { get => default; set { } }
        public float BoxHeight { get => default; set { } }
        public float BoxDepth { get => default; set { } }
        public float SphereRadius { get => default; set { } }
        public float TrPrismWidth { get => default; set { } }
        public float TrPrismHeight { get => default; set { } }
        public float TrPrismDepth { get => default; set { } }
        public bool IsSphereBorderVisible { get => default; set { } }
        public Color SphereBorderColor { get => default; set { } }
        public int NumSphereBorderPoints { get => default; set { } }
        public Color Color { get => default; set { } }
        public Color HoveredColor { get => default; set { } }
        public static float DefaultConeHeight { get => default; }
        public static float DefaultConeRadius { get => default; }
        public static float DefaultPyramidHeight { get => default; }
        public static float DefaultPyramidWidth { get => default; }
        public static float DefaultPyramidDepth { get => default; }

        public GizmoCap3DLookAndFeel() { }
    }
}
