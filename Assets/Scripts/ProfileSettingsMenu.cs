using System;
using Assets.Scripts.ProfileSettings;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProfileSettingsMenu : LobbyFlowMenu
{
    [SerializeField]
    private VerticalLayoutGroup settingsLayoutGroup;
    [SerializeField]
    private GameObject backButton;
    [SerializeField]
    private SettingsSlider mouseSensitivitySlider;
    private IEnumerator mouseSenseSetRoutine;

    protected override LobbyFlowMenuType MenuType => LobbyFlowMenuType.Settings;

    public ProfileSettingsMenu() { }

    public override void Start() { }
    private void Update() { }
    private void SetMouseSensitivitySlider(object value) { }
    public void UpdateBackButtonVisibility() { }
    public override void GoToPreviousMenu() { }
    public void MouseSensitivityChanged() { }
    private IEnumerator MouseSetRoutine() { return default; }

    public void ResetProfileSettings()
    {
        ProfileSettingsManager.ResetToDefaultValues();
    }

    protected override void OnDestroy() { }
}
