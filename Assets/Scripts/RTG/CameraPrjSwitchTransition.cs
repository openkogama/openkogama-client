using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class CameraPrjSwitchTransition
    {
        private IEnumerator _transitionCrtn;
        private MonoBehaviour _targetMono;
        private Camera _targetCamera;
        private float _camFieldOfView = 60f;
        private Vector3 _camFocusPoint;
        private Vector3 _camRestorePosition;
        private Type _transitionType;
        private float _durationInSeconds = 0.23f;
        private float _progress;

        public MonoBehaviour TargetMono { get => default; set { } }
        public Camera TargetCamera { get => default; set { } }
        public Type TransitionType => _transitionType;
        public float DurationInSeconds { get => default; set { } }
        public float Progress => _progress;
        public float CamFieldOfView { get => default; set { } }
        public Vector3 CamFocusPoint { get => default; set { } }
        public bool IsActive { get => default; }

        public event CameraProjectionSwitchBeginHandler TransitionBegin;
        public event CameraProjectionSwitchUpdateHandler TransitionUpdate;
        public event CameraProjectionSwitchBeginHandler TransitionEnd;

        public enum Type
        {
            None = 0,
            ToOrtho = 1,
            ToPerspective = 2
        }

        public CameraPrjSwitchTransition() { }

        public void Begin() { }
        private IEnumerator DoTransition() { return default; }
    }
}
