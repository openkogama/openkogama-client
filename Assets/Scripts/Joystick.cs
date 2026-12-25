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

    private void Awake()
    {
        CreateVirtualAxes();
        elipsoidHelper = new UIElipsoidHelper(MovementRangeX, MovementRangeY);
    }

    private void Update()
    {
        if (dragStart && useSupressAxis)
        {
            supressAxis = joystickLockAxis.UpdateLockToAxis(transform.position, elipsoidHelper.NormalizedDistance(transform.position - startPos));
        }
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
        dragStart = true;
        startPos = data.position;
        transform.position = data.position;
        joystickLockAxis.Reset(data.position);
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
        Vector3 deltaDir = value - startPos;
        if (!elipsoidHelper.IsIdentical(MovementRangeX, MovementRangeY))
        {
            elipsoidHelper = new UIElipsoidHelper(MovementRangeX, MovementRangeY);
        }
        Vector3 vector = elipsoidHelper.Clamp(deltaDir);
        transform.position = startPos + vector;
        float num = deltaMovementModifier.Evaluate(elipsoidHelper.NormalizedDistance(vector));
        Vector3 vector2 = vector.normalized * num;
        if ((supressAxis & SupressAxisFlag.Horizontal) != 0)
        {
            vector2.y = 0f;
        }
        if ((supressAxis & SupressAxisFlag.Vertical) != 0)
        {
            vector2.x = 0f;
        }
        supressAxis = SupressAxisFlag.None;
        m_HorizontalVirtualAxis.Update(vector2.x);
        m_VerticalVirtualAxis.Update(vector2.y);
    }

    private void Reset()
    {
        dragStart = false;
        transform.position = startPos;
        UpdateVirtualAxes(startPos);
    }
}
