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

        public bool UseZoomFactor { get => default; set { } }
        public Color XAxisColor { get => default; set { } }
        public Color YAxisColor { get => default; set { } }
        public Color ZAxisColor { get => default; set { } }
        public float AxisLength { get => default; set { } }

        public GizmoScaleGuideLookAndFeel() { }
    }
}
