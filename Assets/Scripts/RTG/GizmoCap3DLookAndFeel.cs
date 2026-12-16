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
        private float _scale = 1f;
        [SerializeField]
        private bool _useZoomFactor = true;
        [SerializeField]
        private float _coneHeight = 1.65f;
        [SerializeField]
        private float _coneRadius = 0.5f;
        [SerializeField]
        private float _pyramidHeight = 1.65f;
        [SerializeField]
        private float _pyramidWidth = 0.8f;
        [SerializeField]
        private float _pyramidDepth = 0.8f;
        [SerializeField]
        private float _boxWidth = 0.7f;
        [SerializeField]
        private float _boxHeight = 0.7f;
        [SerializeField]
        private float _boxDepth = 0.7f;
        [SerializeField]
        private float _sphereRadius = 0.45f;
        [SerializeField]
        private float _trPrismWidth = 1f;
        [SerializeField]
        private float _trPrismHeight = 1f;
        [SerializeField]
        private float _trPrismDepth = 1f;
        [SerializeField]
        private bool _isSphereBorderVisible;
        [SerializeField]
        private Color _sphereBorderColor = Color.white;
        [SerializeField]
        private int _numSphereBorderPoints = 100;
        [SerializeField]
        private Color _color = new Color(0.8588236f, 0.24313727f, 0.1137255f, 1f);
        [SerializeField]
        private Color _hoveredColor = new Color(0.96470594f, 0.9490197f, 0.19607845f, 1f);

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
