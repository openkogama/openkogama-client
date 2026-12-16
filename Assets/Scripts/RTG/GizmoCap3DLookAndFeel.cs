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

        public GizmoCap3DType CapType
        {
            get
            {
                return _capType;
            }
            set
            {
                _capType = value;
            }
        }

        public GizmoFillMode3D FillMode
        {
            get
            {
                return _fillMode;
            }
            set
            {
                _fillMode = value;
            }
        }

        public GizmoShadeMode ShadeMode
        {
            get
            {
                return _shadeMode;
            }
            set
            {
                _shadeMode = value;
            }
        }

        public float Scale { get => default; set { } }

        public bool UseZoomFactor
        {
            get
            {
                return _useZoomFactor;
            }
            set
            {
                _useZoomFactor = value;
            }
        }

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

        public bool IsSphereBorderVisible
        {
            get
            {
                return _isSphereBorderVisible;
            }
            set
            {
                _isSphereBorderVisible = value;
            }
        }

        public Color SphereBorderColor
        {
            get
            {
                return _sphereBorderColor;
            }
            set
            {
                _sphereBorderColor = value;
            }
        }

        public int NumSphereBorderPoints { get => default; set { } }

        public Color Color
        {
            get
            {
                return _color;
            }
            set
            {
                _color = value;
            }
        }

        public Color HoveredColor
        {
            get
            {
                return _hoveredColor;
            }
            set
            {
                _hoveredColor = value;
            }
        }

        public static float DefaultConeHeight => 1.65f;
        public static float DefaultConeRadius => 0.5f;
        public static float DefaultPyramidHeight => 1.65f;
        public static float DefaultPyramidWidth => 0.8f;
        public static float DefaultPyramidDepth => 0.8f;

        public GizmoCap3DLookAndFeel() { }
    }
}
