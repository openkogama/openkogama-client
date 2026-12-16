using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RTCameraViewports : Singleton<RTG.RTCameraViewports>
    {
        private List<Camera> _cameras = new List<Camera>();

        public Camera FocusCamera { get => default; }
        public int NumCameras { get => default; }

        public event CameraAddedHandler CameraAdded;
        public event CameraRemovedHandler CameraRemoved;
        public event FocusCameraChangedHandler FocusCameraChanged;

        public delegate void CameraAddedHandler(Camera camera);

        public delegate void CameraRemovedHandler(Camera camera);

        public delegate void FocusCameraChangedHandler(Camera oldFocusCam, Camera newFocusCam);

        public RTCameraViewports() { }

        public bool ContainsCamera(Camera camera) { return default; }
        public void AddCamera(Camera camera, Rect normViewRect) { }
        public void AddCamera(Camera camera) { }
        public void RemoveCamera(Camera camera) { }
        public void SetFocusCamera(int cameraIndex) { }
        public void SetFocusCamera(Camera camera) { }
    }
}
