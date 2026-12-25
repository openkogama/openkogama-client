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
    private static readonly string toolTipStr_ButtonDisabled = TM._("Themes can only be changed by the game owner");
    private static readonly string toolTipStr_ButtonEnabled = TM._("Theme options");

    public interface IClickHandler : IEventSystemHandler
    {
        void OpenThemesMenu();
    }

    public ThemeMenuButton() { }

    protected void Awake()
    {
        if (ThemeRepository.Instance.ThemesEnabled)
        {
            SetButtonAvailability(MVGameControllerBase.Game.LocalPlayer.PlanetPermissions);
        }
        else
        {
            button.gameObject.SetActive(value: false);
        }
    }

    private void SetButtonAvailability(List<PlanetPermissionType> planetPermissions)
    {
        if (planetPermissions.Contains(PlanetPermissionType.CanEditWorld))
        {
            button.interactable = true;
            toolTip.SetText(toolTipStr_ButtonEnabled);
        }
        else
        {
            button.interactable = false;
            toolTip.SetText(toolTipStr_ButtonDisabled);
        }
    }

    public void OnClick()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IClickHandler handler, BaseEventData data) =>
        {
            handler.OpenThemesMenu();
        });
    }
}
