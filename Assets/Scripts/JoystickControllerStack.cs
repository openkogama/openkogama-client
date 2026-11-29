using System;
using System.Collections.Generic;
using UnityEngine;

public class JoystickControllerStack : MonoBehaviour
{
    private List<InGameControls> controls;
    [SerializeField]
    private InGameControls avatar;
    [SerializeField]
    private InGameControls basicVehicle;
    [SerializeField]
    private InGameControls jetPackControls;

    public JoystickControllerStack() { }

    private void Awake() { }
    public void PushJoystick(ControlType joystickType) { }
    public void Pop() { }
    private void CreateJoystickFromPrefab(InGameControls prefab) { }
}
