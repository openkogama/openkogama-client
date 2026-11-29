using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class SettingsMenuButton : MonoBehaviour
{
    [SerializeField]
    private ProfileSettingsMenu profileSettingsMenuPrefab;
    [SerializeField]
    private GameObject buttonEnabler;

    public SettingsMenuButton() { }

    private void SetButtonIsActive() { }
    public void ShowSettingsMenu() { }
}
