using System;
using UnityEngine;
using Object = UnityEngine.Object;

public class InGameControls : MonoBehaviour
{
    [SerializeField]
    private InGameButtons inGameButtonsPrefab;
    [SerializeField]
    private GameObject avatarJoystickPrefab;
    [HideInInspector]
    public InGameButtons InGameButtons;

    public InGameControls() { }

    private void Awake()
    {
        InGameButtons = Object.Instantiate(inGameButtonsPrefab);
        InGameButtons.transform.SetParent(transform, worldPositionStays: false);
        GameObject gameObject = Object.Instantiate(avatarJoystickPrefab);
        gameObject.transform.SetParent(transform, worldPositionStays: false);
    }
}
