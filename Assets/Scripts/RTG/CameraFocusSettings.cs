using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraFocusSettings : Settings
    {
        [SerializeField]
        private CameraFocusMode _focusMode;
        [SerializeField]
        private float _constantSpeed;
        [SerializeField]
        private float _smoothTime;
        [SerializeField]
        private float _focusDistanceAdd;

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
