using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ObjectKeyRotationSettings : Settings
    {
        [SerializeField]
        private float _xRotationStep = 90f;
        [SerializeField]
        private float _yRotationStep = 90f;
        [SerializeField]
        private float _zRotationStep = 90f;

        public float XRotationStep { get => default; set { } }
        public float YRotationStep { get => default; set { } }
        public float ZRotationStep { get => default; set { } }

        public ObjectKeyRotationSettings() { }
    }
}
