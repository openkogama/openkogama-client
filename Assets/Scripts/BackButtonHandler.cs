using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class BackButtonHandler : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button invokeButton;
    [SerializeField]
    private KogamaControls kogamaControl;
    [SerializeField]
    private KeyState onKeyState;

    public BackButtonHandler() { }

    private void OnEnable() { }
    private void InvokeButton() { }
    private void OnDisable() { }
}
