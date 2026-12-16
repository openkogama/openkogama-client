using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraMoveSettings : Settings
    {
        private static readonly float _minMoveSpeed = 0.1f;
        [SerializeField]
        private float _moveSpeed = 6f;
        [SerializeField]
        private float _accelerationRate = 15f;

        public float MoveSpeed { get => default; set { } }
        public float AccelerationRate { get => default; set { } }

        public CameraMoveSettings() { }
        static CameraMoveSettings() { }
    }
}
