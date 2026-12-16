using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoScaleGuideLookAndFeel
    {
        [SerializeField]
        private bool _useZoomFactor;
        [SerializeField]
        private Color _xAxisColor;
        [SerializeField]
        private Color _yAxisColor;
        [SerializeField]
        private Color _zAxisColor;
        [SerializeField]
        private float _axisLength;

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

        public Color XAxisColor
        {
            get
            {
                return _xAxisColor;
            }
            set
            {
                _xAxisColor = value;
            }
        }

        public Color YAxisColor
        {
            get
            {
                return _yAxisColor;
            }
            set
            {
                _yAxisColor = value;
            }
        }

        public Color ZAxisColor
        {
            get
            {
                return _zAxisColor;
            }
            set
            {
                _zAxisColor = value;
            }
        }

        public float AxisLength { get => default; set { } }

        public GizmoScaleGuideLookAndFeel() { }
    }
}
