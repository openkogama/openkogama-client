using System;
using System.Collections.Generic;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TeamRequirementSettings : MonoBehaviour, IHandleSettingChanged
{
    [SerializeField]
    private SettingsBase settingsBase;
    [SerializeField]
    private SettingsButton buttonTeamNone;
    [SerializeField]
    private SettingsButton buttonTeamBlue;
    [SerializeField]
    private SettingsButton buttonTeamRed;
    [SerializeField]
    private SettingsButton buttonTeamGreen;
    [SerializeField]
    private SettingsButton buttonTeamYellow;
    [SerializeField]
    private UnityEngine.UI.Text buttonTeamBlueName;
    [SerializeField]
    private UnityEngine.UI.Text buttonTeamRedName;
    [SerializeField]
    private UnityEngine.UI.Text buttonTeamGreenName;
    [SerializeField]
    private UnityEngine.UI.Text buttonTeamYellowName;
    [SerializeField]
    private Outline outlineTeamNone;
    [SerializeField]
    private Outline outlineTeamRed;
    [SerializeField]
    private Outline outlineTeamBlue;
    [SerializeField]
    private Outline outlineTeamGreen;
    [SerializeField]
    private Outline outlineTeamYellow;
    private Outline currentOutline;

    public TeamRequirementSettings() { }

    public void Initialize(int woID, GameObject root) { }

    public void OnSettingChanged(string key, object value)
    {
        currentOutline.enabled = false;
        switch ((MVTeam)value)
        {
        case MVTeam.Blue:
            currentOutline = outlineTeamBlue;
            break;
        case MVTeam.Red:
            currentOutline = outlineTeamRed;
            break;
        case MVTeam.Green:
            currentOutline = outlineTeamGreen;
            break;
        case MVTeam.Yellow:
            currentOutline = outlineTeamYellow;
            break;
        default:
            currentOutline = outlineTeamNone;
            break;
        }
        currentOutline.enabled = true;
        settingsBase.OnSettingChanged(key, Convert.ToInt32(value));
    }
}
