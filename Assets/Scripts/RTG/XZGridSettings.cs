using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class XZGridSettings : Settings
    {
        [SerializeField]
        private bool _isVisible = true;
        [SerializeField]
        private float _cellSizeX = 1f;
        [SerializeField]
        private float _cellSizeZ = 1f;
        [SerializeField]
        private float _yOffset;
        [SerializeField]
        private Vector3 _rotationAngles;
        [SerializeField]
        private float _upDownStep = 1f;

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

        public float CellSizeX { get => default; set { } }
        public float CellSizeZ { get => default; set { } }
        public Vector3 RotationAngles { get => default; set { } }

        public float YOffset
        {
            get
            {
                return _yOffset;
            }
            set
            {
                _yOffset = value;
            }
        }

        public float UpDownStep { get => default; set { } }

        public XZGridSettings() { }
    }
}
