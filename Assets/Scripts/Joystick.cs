using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityStandardAssets.CrossPlatformInput;

public class Joystick : JoystickBase
{
    private bool dragStart;
    private SupressAxisFlag supressAxis;
    private UIElipsoidHelper elipsoidHelper;
    private Vector3 startPos;
    private CrossPlatformInputManager.VirtualAxis m_HorizontalVirtualAxis;
    private CrossPlatformInputManager.VirtualAxis m_VerticalVirtualAxis;
    [SerializeField]
    private int baseMovementRangeX = 40;
    [SerializeField]
    private int baseMovementRangeY = 40;
    private JoystickLockAxis joystickLockAxis = new JoystickLockAxis();
    [SerializeField]
    private string horizontalAxisName = "Horizontal";
    [SerializeField]
    private string verticalAxisName = "Vertical";
    [SerializeField]
    private AnimationCurve deltaMovementModifier;
    [SerializeField]
    private bool useSupressAxis = true;

    private float MovementRangeX => (float)baseMovementRangeX * ResolutionManager.PixelsToPhysicalDistance.x;
    private float MovementRangeY => (float)baseMovementRangeY * ResolutionManager.PixelsToPhysicalDistance.x;

    [Flags]
    public enum SupressAxisFlag
    {
        None = 0,
        Horizontal = 1,
        Vertical = 2
    }

    public Joystick() { }

    private void Awake() { }
    private void Update() { }
    private void OnEnable() { }

    private void OnDisable()
    {
        Reset();
    }

    public override void OnDrag(PointerEventData data)
    {
        UpdateVirtualAxes(data.position);
    }

    public override void OnPointerUp(PointerEventData data)
    {
        Reset();
    }

    public override void OnPointerDown(PointerEventData data) { }
    private void CreateVirtualAxes() { }
    private void RegisterAxes() { }
    private void UpdateVirtualAxes(Vector3 value) { }
    private void Reset() { }
}
