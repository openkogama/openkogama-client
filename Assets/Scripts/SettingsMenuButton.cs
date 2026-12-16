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

    private void SetButtonIsActive()
    {
        buttonEnabler.SetActive(value: true);
    }

    public void ShowSettingsMenu()
    {
        ProfileSettingsMenu newSettingsMenu = UnityEngine.Object.Instantiate(profileSettingsMenuPrefab);
        ExecuteEvents.ExecuteHierarchy(base.gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.PopGroups(UIGroupFlags.InventoryUI | UIGroupFlags.InventoryUISubMenu);
        });
        ExecuteEvents.ExecuteHierarchy(base.gameObject, null, (IUIStack x, BaseEventData y) =>
        {
            x.Push(newSettingsMenu.gameObject, UIPushOption.HideAll | UIPushOption.InvisibleBlocker, null, UIGroupFlags.InventoryUI);
        });
    }
}
