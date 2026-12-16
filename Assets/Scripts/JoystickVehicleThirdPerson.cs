using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityStandardAssets.CrossPlatformInput;

public class JoystickVehicleThirdPerson : JoystickBase
{
    private Vector3 startPos;
    private CrossPlatformInputManager.VirtualAxis m_HorizontalVirtualAxis;
    private CrossPlatformInputManager.VirtualAxis m_VerticalVirtualAxis;
    [SerializeField]
    private int baseMovementRangeX = 40;
    [SerializeField]
    private int baseMovementRangeY = 40;
    [SerializeField]
    private string horizontalAxisName = "Horizontal";
    [SerializeField]
    private string verticalAxisName = "Vertical";
    [SerializeField]
    private AnimationCurve deltaMovementModifierX;
    [SerializeField]
    private AnimationCurve deltaMovementModifierY;
    private float desiredDeltaX;
    private float currentDeltaX;

    private float MovementRangeX => (float)baseMovementRangeX * ResolutionManager.PixelsToPhysicalDistance.x;
    private float MovementRangeY => (float)baseMovementRangeY * ResolutionManager.PixelsToPhysicalDistance.x;

    public JoystickVehicleThirdPerson() { }

    private void Awake() { }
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
