using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class RTCustomObjectInteractionSettings : Settings
    {
        [SerializeField]
        private Vector3 _noVolumeObjectSize = Vector3.one * 0.5f;

        public Vector3 NoVolumeObjectSize { get => default; set { } }

        public RTCustomObjectInteractionSettings() { }
    }
}
