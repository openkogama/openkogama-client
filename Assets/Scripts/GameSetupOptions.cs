using System;
using System.Collections.Generic;
using MV.Common;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using UnityEngine;
using UnityEngine.UI;

public class GameSetupOptions : MonoBehaviour
{
    [SerializeField]
    private ToggleButtonAnimation reviveToggleButton;
    private static bool isReviveEnabled = true;
    private static bool reviveUpdated;

    public static bool IsReviveEnabled
    {
        get
        {
            if (reviveUpdated)
            {
                return isReviveEnabled;
            }
            reviveUpdated = true;
            MVGameOptionDataObject singletonWorldObject = MVGameControllerBase.WOCM.GetSingletonWorldObject<MVGameOptionDataObject>();
            List<KogamaSettingValueWrapperBase> getOptions = singletonWorldObject.GameOptionSettingsManager.GetOptions;
            foreach (KogamaSettingValueWrapperBase item in getOptions)
            {
                if (item is KogamaSettingBoolBase)
                {
                    KogamaSettingBoolBase kogamaSettingBoolBase = (KogamaSettingBoolBase)item;
                    if (kogamaSettingBoolBase.Key == "AllowRevive")
                    {
                        isReviveEnabled = kogamaSettingBoolBase.ValueBool;
                        return isReviveEnabled;
                    }
                }
            }
            return isReviveEnabled;
        }
    }

    public GameSetupOptions() { }

    private void Start()
    {
        isReviveEnabled = IsReviveEnabled;
        if (isReviveEnabled)
        {
            reviveToggleButton.ToggleOn();
        }
        else
        {
            reviveToggleButton.ToggleOff();
        }
        UpdateToggleInteractability();
    }

    private void UpdateToggleInteractability()
    {
        bool flag = MVGameControllerBase.Game.LocalPlayer.PlanetPermissions.Contains(PlanetPermissionType.CanEditSettings);
        Debug.Log("CanEditSettings: " + flag);
        if (reviveToggleButton != null)
        {
            reviveToggleButton.IsInteractable = flag;
            reviveToggleButton.GetComponent<Button>().interactable = flag;
        }
    }

    public void ToggleRevive()
    {
        isReviveEnabled = !isReviveEnabled;
        reviveUpdated = false;
        MVGameOptionDataObject singletonWorldObject = MVGameControllerBase.WOCM.GetSingletonWorldObject<MVGameOptionDataObject>();
        List<KogamaSettingValueWrapperBase> getOptions = singletonWorldObject.GameOptionSettingsManager.GetOptions;
        foreach (KogamaSettingValueWrapperBase item in getOptions)
        {
            Debug.Log(item);
            if (item is KogamaSettingBoolBase)
            {
                KogamaSettingBoolBase kogamaSettingBoolBase = (KogamaSettingBoolBase)item;
                if (kogamaSettingBoolBase.Key == "AllowRevive")
                {
                    kogamaSettingBoolBase.ValueBool = isReviveEnabled;
                    singletonWorldObject.UpdateSetting(kogamaSettingBoolBase);
                    break;
                }
            }
        }
        singletonWorldObject.Submit();
        Debug.Log("Revive enabled: " + isReviveEnabled);
    }
}
