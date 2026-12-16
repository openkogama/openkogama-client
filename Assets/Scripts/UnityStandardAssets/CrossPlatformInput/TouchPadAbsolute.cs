using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UnityStandardAssets.CrossPlatformInput
{
    [RequireComponent(typeof(Image))]
    public class TouchPadAbsolute : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        private CrossPlatformInputManager.VirtualAxis horizontalVirtualAxis;
        private CrossPlatformInputManager.VirtualAxis verticalVirtualAxis;
        private Vector2 previousInputPosition;
        private bool dragging;
        private State state = State.Horizontal | State.Vertical;
        public string horizontalAxisName = "Horizontal";
        public string verticalAxisName = "Vertical";
        public string onTouchButtonName = "";
        private int fingerId = -1;

        public State AxisState
        {
            set
            {
                state = value;
            }
        }

        [Flags]
        public enum State
        {
            None = 0,
            Horizontal = 1,
            Vertical = 2
        }

        public TouchPadAbsolute() { }

        private void OnDisable() { }
        private void Awake() { }
        private void OnEnable() { }
        private void Update() { }
        private void CreateVirtualAxes() { }
        private void RegisterAxes() { }
        private void SetOnPointButton(bool isDown) { }
        private void UpdateVirtualAxes(Vector3 value) { }
        public void OnPointerUp(PointerEventData data) { }
        public void OnPointerDown(PointerEventData data) { }
        private void UpdateAxis() { }
        private void Reset() { }
        private bool TryGetTouch(out Touch touch, int fingerId) { touch = default; return default; }
    }
}
