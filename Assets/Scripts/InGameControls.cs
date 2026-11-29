using System;
using UnityEngine;

public class InGameControls : MonoBehaviour
{
    [SerializeField]
    private InGameButtons inGameButtonsPrefab;
    [SerializeField]
    private GameObject avatarJoystickPrefab;
    [HideInInspector]
    public InGameButtons InGameButtons;

    public InGameControls() { }

    private void Awake() { }
}
