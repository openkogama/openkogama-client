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

        public Color FirstColor
        {
            get
            {
                return _firstColor;
            }
            set
            {
                _firstColor = value;
            }
        }

        public Color SecondColor
        {
            get
            {
                return _secondColor;
            }
            set
            {
                _secondColor = value;
            }
        }

        public float GradientOffset { get => default; set { } }

        public bool IsVisible
        {
            get
            {
                return _isVisible;
            }
            set
            {
                _isVisible = value;
            }
        }

        public CameraBackgroundSettings() { }
    }
}
