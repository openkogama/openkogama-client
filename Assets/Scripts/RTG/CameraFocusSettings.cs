using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraFocusSettings : Settings
    {
        [SerializeField]
        private CameraFocusMode _focusMode = CameraFocusMode.Smooth;
        [SerializeField]
        private float _constantSpeed = 10f;
        [SerializeField]
        private float _smoothTime = 1.5f;
        [SerializeField]
        private float _focusDistanceAdd = 1.2f;

        public CameraFocusMode FocusMode
        {
            get
            {
                return _focusMode;
            }
            set
            {
                _focusMode = value;
            }
        }

        public float ConstantSpeed { get => default; set { } }
        public float SmoothTime { get => default; set { } }
        public float FocusDistanceAdd { get => default; set { } }

        public CameraFocusSettings() { }
    }
}
