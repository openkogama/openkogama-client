using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ObjectKeyRotationSettings : Settings
    {
        [SerializeField]
        private float _xRotationStep;
        [SerializeField]
        private float _yRotationStep;
        [SerializeField]
        private float _zRotationStep;

        public float XRotationStep { get => default; set { } }
        public float YRotationStep { get => default; set { } }
        public float ZRotationStep { get => default; set { } }

        public ObjectKeyRotationSettings() { }
    }
}
