using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class RTSceneGrid : MonoSingleton<RTG.RTSceneGrid>, IXZGrid
    {
        [SerializeField]
        private SceneGridHotkeys _hotkeys = new SceneGridHotkeys();
        [SerializeField]
        private XZGridSettings _settings = new XZGridSettings();
        [SerializeField]
        private XZGridLookAndFeel _lookAndFeel = new XZGridLookAndFeel();
        private List<Camera> _renderIgnoreCameras = new List<Camera>();

        public Quaternion Rotation { get => default; }
        public Vector3 Right { get => default; }
        public Vector3 Look { get => default; }
        public Vector3 Normal { get => default; }
        public Plane WorldPlane { get => default; }
        public Matrix4x4 WorldMatrix { get => default; }

        public float YOffset
        {
            get
            {
                return _settings.YOffset;
            }
            set
            {
                _settings.YOffset = value;
            }
        }

        public SceneGridHotkeys Hotkeys => _hotkeys;
        public XZGridSettings Settings => _settings;
        public XZGridLookAndFeel LookAndFeel => _lookAndFeel;

        private enum SnapToPointMode
        {
            Exact = 0,
            ClosestExtremity = 1
        }

        public RTSceneGrid() { }

        public void Initialize_SystemCall()
        {
            MonoSingleton<RTInputDevice>.Get.Device.DoubleTap += OnInputDeviceDoubleTap;
        }

        public bool IsRenderIgnoreCamera(Camera camera) { return default; }
        public void AddRenderIgnoreCamera(Camera camera) { }
        public void RemoveRenderIgnoreCamera(Camera camera) { }
        public XZGridCell CellFromWorldPoint(Vector3 worldPoint) { return default; }
        public bool Raycast(Ray ray, out float t) { t = default; return default; }
        public void Update_SystemCall() { }
        public void Render_SystemCall(Camera renderCamera) { }
        private void MoveUp() { }
        private void MoveDown() { }
        private float CalculateCellFadeZoom(Camera camera) { return default; }
        private SceneRaycastHit GetSceneHitForGridSnap() { return default; }
        private void OnInputDeviceDoubleTap(IInputDevice inputDevice, Vector2 position) { }
        private void SnapToObjectHitPoint(GameObjectRayHit objectHit, SnapToPointMode snapMode) { }
    }
}
