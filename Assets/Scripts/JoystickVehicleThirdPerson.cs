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

    private void Awake()
    {
        CreateVirtualAxes();
    }

    private void OnEnable()
    {
        RegisterAxes();
    }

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

    public override void OnPointerDown(PointerEventData data)
    {
        startPos = data.position;
        transform.position = data.position;
    }

    private void CreateVirtualAxes()
    {
        m_HorizontalVirtualAxis = new CrossPlatformInputManager.VirtualAxis(horizontalAxisName);
        m_VerticalVirtualAxis = new CrossPlatformInputManager.VirtualAxis(verticalAxisName);
    }

    private void RegisterAxes()
    {
        CrossPlatformInputManager.RegisterVirtualAxis(m_HorizontalVirtualAxis);
        CrossPlatformInputManager.RegisterVirtualAxis(m_VerticalVirtualAxis);
    }

    private void UpdateVirtualAxes(Vector3 value)
    {
        Vector3 vector = value - startPos;
        vector.x = Mathf.Clamp(vector.x, 0f - MovementRangeX, MovementRangeX);
        vector.y = Mathf.Clamp(vector.y, 0f - MovementRangeY, MovementRangeY);
        transform.position = startPos + vector;
        float num = Mathf.Sign(vector.x);
        float num2 = Mathf.Sign(vector.y);
        desiredDeltaX = deltaMovementModifierX.Evaluate(Mathf.Abs(vector.x / MovementRangeX)) * num;
        float value2 = deltaMovementModifierY.Evaluate(Mathf.Abs(vector.y / MovementRangeY)) * num2;
        currentDeltaX = desiredDeltaX;
        m_HorizontalVirtualAxis.Update(currentDeltaX);
        m_VerticalVirtualAxis.Update(value2);
    }

    private void Reset()
    {
        transform.position = startPos;
        desiredDeltaX = 0f;
        currentDeltaX = 0f;
        UpdateVirtualAxes(startPos);
    }
}
