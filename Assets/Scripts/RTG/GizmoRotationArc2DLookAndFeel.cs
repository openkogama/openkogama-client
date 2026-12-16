using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoRotationArc2DLookAndFeel
    {
        [SerializeField]
        private bool _useShortestRotation;
        [SerializeField]
        private GizmoRotationArcFillFlags _fillFlags;
        [SerializeField]
        private Color _color;
        [SerializeField]
        private Color _borderColor;

        public bool UseShortestRotation
        {
            get
            {
                return _useShortestRotation;
            }
            set
            {
                _useShortestRotation = value;
            }
        }

        public GizmoRotationArcFillFlags FillFlags
        {
            get
            {
                return _fillFlags;
            }
            set
            {
                _fillFlags = value;
            }
        }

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

        public Color BorderColor
        {
            get
            {
                return _borderColor;
            }
            set
            {
                _borderColor = value;
            }
        }

        public GizmoRotationArc2DLookAndFeel() { }
    }
}
