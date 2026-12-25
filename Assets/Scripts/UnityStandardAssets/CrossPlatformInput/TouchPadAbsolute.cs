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

        private void OnDisable()
        {
            dragging = false;
            UpdateVirtualAxes(Vector3.zero);
            state = State.Horizontal | State.Vertical;
        }

        private void Awake()
        {
            CreateVirtualAxes();
        }

        private void OnEnable()
        {
            RegisterAxes();
        }

        private void Update()
        {
            if (dragging)
            {
                UpdateAxis();
            }
        }

        private void CreateVirtualAxes()
        {
            horizontalVirtualAxis = new CrossPlatformInputManager.VirtualAxis(horizontalAxisName);
            verticalVirtualAxis = new CrossPlatformInputManager.VirtualAxis(verticalAxisName);
        }

        private void RegisterAxes()
        {
            CrossPlatformInputManager.RegisterVirtualAxis(horizontalVirtualAxis);
            CrossPlatformInputManager.RegisterVirtualAxis(verticalVirtualAxis);
        }

        private void SetOnPointButton(bool isDown)
        {
            if (onTouchButtonName != "")
            {
                if (isDown)
                {
                    CrossPlatformInputManager.SetButtonDown(onTouchButtonName);
                }
                else
                {
                    CrossPlatformInputManager.SetButtonUp(onTouchButtonName);
                }
            }
        }

        private void UpdateVirtualAxes(Vector3 value)
        {
            if ((state & State.Horizontal) != 0)
            {
                horizontalVirtualAxis.Update(value.x);
            }
            if ((state & State.Vertical) != 0)
            {
                verticalVirtualAxis.Update(value.y);
            }
        }

        public void OnPointerUp(PointerEventData data)
        {
            state = State.Horizontal | State.Vertical;
            dragging = false;
            SetOnPointButton(isDown: false);
            fingerId = -1;
            UpdateVirtualAxes(Vector3.zero);
        }

        public void OnPointerDown(PointerEventData data)
        {
            if (!dragging)
            {
                dragging = true;
                SetOnPointButton(isDown: true);
                fingerId = data.pointerId;
                previousInputPosition = data.position;
            }
        }

        private void UpdateAxis()
        {
            Touch touch;
            if (!TryGetTouch(out touch, fingerId))
            {
                Reset();
                return;
            }
            Vector2 physicalDistanceToPixels = ResolutionManager.PhysicalDistanceToPixels;
            Vector2 vector = previousInputPosition - touch.position;
            previousInputPosition = touch.position;
            UpdateVirtualAxes(new Vector3(0f - physicalDistanceToPixels.x * vector.x, physicalDistanceToPixels.y * vector.y, 0f));
        }

        private void Reset()
        {
            fingerId = -1;
            dragging = false;
            SetOnPointButton(isDown: false);
            UpdateVirtualAxes(Vector3.zero);
        }

        private bool TryGetTouch(out Touch touch, int fingerId) { touch = default; return default; }
    }
}
