using System;
using ThemeAttributes;
using UnityEngine;
using UnityEngine.UI;

public class ThemeFogTypeSelector : IntAttribute.Setter
{
    [SerializeField]
    private UnityEngine.UI.Text settingNameLabel;
    [SerializeField]
    private UnityEngine.UI.Text presetNameLabel;
    private Action<int> onChange;
    private int modeIndex;
    private NamedFogMode[] availableModes;

    private class NamedFogMode
    {
        public FogMode Mode { get; set; }
        public string Name { get; set; }

        public NamedFogMode() { }
    }

    public ThemeFogTypeSelector() { }

    public override void Initialize(IntAttribute attrib, Action<int> onChange) { }
    public void Decrement() { }
    public void Increment() { }
    private int Constrain(int value) { return default; }
    public void OnSettingChanged() { }
}
