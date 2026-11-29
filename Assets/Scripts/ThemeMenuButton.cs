using System;
using System.Collections.Generic;
using MV.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ThemeMenuButton : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button button;
    [SerializeField]
    private ToolTip toolTip;
    private static readonly string toolTipStr_ButtonDisabled;
    private static readonly string toolTipStr_ButtonEnabled;

    public interface IClickHandler : IEventSystemHandler
    {
        void OpenThemesMenu();
    }

    public ThemeMenuButton() { }
    static ThemeMenuButton() { }

    protected void Awake() { }
    private void SetButtonAvailability(List<PlanetPermissionType> planetPermissions) { }
    public void OnClick() { }
}
