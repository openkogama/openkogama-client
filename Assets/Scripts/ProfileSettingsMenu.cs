using MV.WorldObject.MetaData;
using MV.Common;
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

    public override void Start()
    {
        base.Start();
        mouseSensitivitySlider.slider.value = (float)ProfileSettingsManager.GetSettingValue(ProfileSettingKey.MouseSensitivity);
        mouseSensitivitySlider.slider.minValue = 1f;
        mouseSensitivitySlider.slider.maxValue = 100f;
        Dictionary<ProfileSettingKey, Action<object>> profileSettingsChanged = ProfileSettingsManager.ProfileSettingsChanged;
        profileSettingsChanged[ProfileSettingKey.MouseSensitivity] = (Action<object>)Delegate.Combine(profileSettingsChanged[ProfileSettingKey.MouseSensitivity], new Action<object>(SetMouseSensitivitySlider));
    }

    private void Update()
    {
        bool flag = (MVGameControllerBase.GameMode == MVGameMode.Play || MVGameControllerBase.GameMode == MVGameMode.SpacePlay) && !MVGameControllerBase.PlayModeUI.IsInLobby;
        bool flag2 = MVGameControllerBase.GameMode == MVGameMode.Edit || MVGameControllerBase.GameMode == MVGameMode.SpaceEdit;
        if (flag2 || flag)
        {
            MVGameControllerBase.MainCameraManager.CamMaskMode = MaskMode.Default;
        }
    }

    private void SetMouseSensitivitySlider(object value)
    {
        mouseSensitivitySlider.slider.value = (float)value;
    }

    public void UpdateBackButtonVisibility()
    {
        backButton.SetActive(true);
    }

    public override void GoToPreviousMenu()
    {
        MVGameControllerBase.MainCameraManager.CamMaskMode = MaskMode.Default;
        GoToMenu(GetPreviousMenuType());
    }

    public void MouseSensitivityChanged()
    {
        if (mouseSenseSetRoutine == null)
        {
            mouseSenseSetRoutine = MouseSetRoutine();
            Coroutines.Start(mouseSenseSetRoutine);
        }
    }

    private IEnumerator MouseSetRoutine()
    {
        yield return new WaitForSeconds(1f);
        float value = Mathf.Round(mouseSensitivitySlider.slider.value / mouseSensitivitySlider.interval) * mouseSensitivitySlider.interval;
        value = Mathf.Clamp(value, 1f, 100f);
        ProfileSettingsManager.SetSettingValue(ProfileSettingKey.MouseSensitivity, value);
        mouseSenseSetRoutine = null;
    }

    public void ResetProfileSettings()
    {
        ProfileSettingsManager.ResetToDefaultValues();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (mouseSenseSetRoutine != null)
        {
            Coroutines.Stop(mouseSenseSetRoutine);
        }
        Dictionary<ProfileSettingKey, Action<object>> profileSettingsChanged = ProfileSettingsManager.ProfileSettingsChanged;
        profileSettingsChanged[ProfileSettingKey.MouseSensitivity] = (Action<object>)Delegate.Remove(profileSettingsChanged[ProfileSettingKey.MouseSensitivity], new Action<object>(SetMouseSensitivitySlider));
    }
}
