using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoRotationArc3DLookAndFeel
    {
        [SerializeField]
        private bool _useShortestRotation;
        [SerializeField]
        private GizmoRotationArcFillFlags _fillFlags;
        [SerializeField]
        private Color _color;
        [SerializeField]
        private Color _borderColor;

        public bool UseShortestRotation { get => default; set { } }
        public GizmoRotationArcFillFlags FillFlags { get => default; set { } }
        public Color Color { get => default; set { } }
        public Color BorderColor { get => default; set { } }

        public GizmoRotationArc3DLookAndFeel() { }
    }
}
