using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GamePointSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsSlider gamePointsAwardedSlider;
    [SerializeField]
    private SettingsInputFieldSlider gamePointsAwardedInputField;
    private int woID;
    private const string gamePointAwardedString = "gamePointAmount";

    public GamePointSettings() { }

    public void Initialize(int woID, GameObject root) { }
    public void OnSettingChanged(string key, object value) { }
    private void UpdateData() { }
    private void OnDestroy() { }
}
