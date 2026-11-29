using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraBackgroundSettings : Settings
    {
        [SerializeField]
        private Color _firstColor;
        [SerializeField]
        private Color _secondColor;
        [SerializeField]
        private float _gradientOffset;
        [SerializeField]
        private bool _isVisible;

        public Color FirstColor { get => default; set { } }
        public Color SecondColor { get => default; set { } }
        public float GradientOffset { get => default; set { } }
        public bool IsVisible { get => default; set { } }

        public CameraBackgroundSettings() { }
    }
}
