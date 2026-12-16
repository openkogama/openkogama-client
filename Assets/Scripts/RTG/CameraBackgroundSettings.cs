using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraBackgroundSettings : Settings
    {
        [SerializeField]
        private Color _firstColor = new Color(0.2784314f, 0.2784314f, 0.2784314f, 1f);
        [SerializeField]
        private Color _secondColor = Color.black;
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
