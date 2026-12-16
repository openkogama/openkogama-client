using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RTCameraBackground : MonoSingleton<RTG.RTCameraBackground>
    {
        [SerializeField]
        private CameraBackgroundSettings _bkSettings;
        [SerializeField]
        private List<Camera> _renderIgnoreCameras = new List<Camera>();
        private Dictionary<Camera, CameraBackgroundSettings> _cameraToBkSettings = new Dictionary<Camera, CameraBackgroundSettings>();

        public CameraBackgroundSettings Settings => _bkSettings;

        public RTCameraBackground() { }

        public void SetCameraBkSettings(Camera camera, CameraBackgroundSettings bkSettings) { }
        public List<Camera> GetAllRenderIgnoreCameras() { return default; }
        public bool IsRenderIgnoreCamera(Camera camera) { return default; }
        public void AddRenderIgnoreCamera(Camera camera) { }
        public void RemoveRenderIgnoreCamera(Camera camera) { }
        public void Render_SystemCall(Camera renderCamera) { }
    }
}
