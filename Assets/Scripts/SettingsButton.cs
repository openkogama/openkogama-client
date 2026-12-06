using System;
using MV.WorldObject;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(UnityEngine.UI.Button))]
public class SettingsButton : MonoBehaviour
{
    [SerializeField]
    private UnityEngine.UI.Button button;
    private string key;
    private int value;

    public SettingsButton() { }

    public void Initialize(string key, int value, MVTeam team, bool hasTeam)
    {
        button.interactable = hasTeam;
        GetComponentInChildren<ColorStyleObject>().UpdateColorStyle(Styles.GetTeamColorStyle(team, !hasTeam, alwaysColor: true));
        this.key = key;
        this.value = value;
        button.onClick.AddListener(ValueChanged);
    }

    private void ValueChanged()
    {
        ExecuteEvents.ExecuteHierarchy(gameObject, null, (IHandleSettingChanged handler, BaseEventData data) =>
        {
            handler.OnSettingChanged(key, value);
        });
    }
}
