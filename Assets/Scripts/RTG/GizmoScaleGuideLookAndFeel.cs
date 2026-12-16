using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoScaleGuideLookAndFeel
    {
        [SerializeField]
        private bool _useZoomFactor = true;
        [SerializeField]
        private Color _xAxisColor = new Color(0.8588236f, 0.24313727f, 0.1137255f, 1f);
        [SerializeField]
        private Color _yAxisColor = new Color(0.6039216f, 0.95294124f, 0.28235295f, 1f);
        [SerializeField]
        private Color _zAxisColor = new Color(0.227451f, 0.4784314f, 0.9725491f, 1f);
        [SerializeField]
        private float _axisLength = 2f;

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
