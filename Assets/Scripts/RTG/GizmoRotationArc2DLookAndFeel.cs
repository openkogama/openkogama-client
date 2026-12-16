using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoRotationArc2DLookAndFeel
    {
        [SerializeField]
        private bool _useShortestRotation = true;
        [SerializeField]
        private GizmoRotationArcFillFlags _fillFlags = (GizmoRotationArcFillFlags)3;
        [SerializeField]
        private Color _color = new Color(0.5f, 0.5f, 0.5f, 0.1f);
        [SerializeField]
        private Color _borderColor = new Color(0.8f, 0.8f, 0.8f, 0.8f);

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
