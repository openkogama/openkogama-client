using System;
using MV.WorldObject.ThemesData;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ThemeMenuController : MonoBehaviour, ThemeMenuButton.IClickHandler
{
    [SerializeField]
    private ThemeSelection selectionPrefab;
    [SerializeField]
    private ThemeSettingsMenu settingsPrefab;
    [SerializeField]
    private ThemePreviewSettingsMenu previewSettingsPrefab;

    public ThemeMenuController() { }

    public void OpenThemesMenu() { }
    public void OpenSelection() { }
    public void OpenSettings(Theme theme) { }
    public void OpenSettingsForPreview(Theme theme, ThemeData entry) { }
}
