using System;
using UnityEngine;

namespace RTG
{
    public static class CameraFocus
    {
        public class Data
        {
            private Vector3 _cameraWorldPosition;
            private Vector3 _focusPoint;
            private float _focusPointOffset;

            public Vector3 CameraWorldPosition { get => default; }
            public Vector3 FocusPoint { get => default; }
            public float FocusPointOffset { get => default; }

            public Data(Vector3 cameraWorldPosition, Vector3 focusPoint) { }
        }

        public static Data CalculateFocusData(Camera camera, AABB focusAABB, CameraFocusSettings focusSettings) { return default; }
    }
}
