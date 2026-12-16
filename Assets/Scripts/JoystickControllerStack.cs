using System;
using System.Collections.Generic;
using UnityEngine;

public class JoystickControllerStack : MonoBehaviour
{
    private List<InGameControls> controls = new List<InGameControls>();
    [SerializeField]
    private InGameControls avatar;
    [SerializeField]
    private InGameControls basicVehicle;
    [SerializeField]
    private InGameControls jetPackControls;

    public JoystickControllerStack() { }

    private void Awake()
    {
        MVGameControllerBase.RegisterJoystickControllerStack(this);
        CreateJoystickFromPrefab(avatar);
    }

    public void PushJoystick(ControlType joystickType)
    {
        InGameControls prefab;
        switch (joystickType)
        {
        case ControlType.Avatar:
            prefab = avatar;
            break;
        case ControlType.BasicVehicle:
            prefab = basicVehicle;
            break;
        case ControlType.Jetpack:
            prefab = jetPackControls;
            break;
        default:
            Debug.LogError("Pushing unknown joystick");
            prefab = jetPackControls;
            break;
        }
        CreateJoystickFromPrefab(prefab);
    }

    public void Pop()
    {
        Debug.Log("Pop");
        InGameControls inGameControls = controls[controls.Count - 1];
        controls.RemoveAt(controls.Count - 1);
        Destroy(inGameControls.gameObject);
        controls[controls.Count - 1].gameObject.SetActive(value: true);
    }

    private void CreateJoystickFromPrefab(InGameControls prefab)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Controls prefab not set!");
            prefab = avatar;
        }
        InGameControls inGameControls = Instantiate(prefab);
        if (controls.Count != 0)
        {
            controls[controls.Count - 1].gameObject.SetActive(value: false);
        }
        inGameControls.gameObject.SetActive(value: true);
        controls.Add(inGameControls);
        inGameControls.transform.SetParent(transform, worldPositionStays: false);
    }
}
