using System;
using System.Collections.Generic;
using UnityEngine;

public class ThemeRepository : ScriptableObject
{
    [SerializeField]
    private List<Theme> themePrefabs;
    private Dictionary<string, Theme> IdentifierToTheme;

    public static ThemeRepository Instance { get; private set; }
    public bool ThemesEnabled { get; set; }
    public int CurrentThemeWoid { get => default; }
    public Theme CurrentThemeVisualization { get => default; }
    public string CurrentThemeIdentifier { get => default; }
    public bool SkyboxOverride { get => default; }
    public bool ThemeIsActive { get => default; }
    private ThemeWorldObject CurrentTheme { get => default; }

    public ThemeRepository() { }

    public void Initialize() { }
    public static void Destroy() { }
    public Theme GetThemePrefab(string identifier) { return default; }
    public Theme CreateTemporaryThemeVisualization(string identifier) { return default; }
    public void DestroyTemporary(Theme theme) { }
}
