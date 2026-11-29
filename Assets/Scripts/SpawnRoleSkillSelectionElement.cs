using System;
using MV.Common;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpawnRoleSkillSelectionElement : MonoBehaviour
{
    [SerializeField]
    private Transform imageContainer;
    [SerializeField]
    private UnityEngine.UI.Text nameText;
    [SerializeField]
    private UnityEngine.UI.Text spawnRoleCostText;
    [SerializeField]
    private SpawnRoleSkillInfoButton infoButton;
    [SerializeField]
    private GameObject cogWheelIcon;
    [SerializeField]
    private float iconHeight;
    [SerializeField]
    private float iconWidth;
    [SerializeField]
    private ColorStyle iconColor;
    [SerializeField]
    private ColorStyle iconBackgroundColor;
    private int skillCost;
    private int spawnRoleCost;
    private GamePassTier spawnRoleTier;
    private KogamaSettingValueWrapperBase skillSetting;
    private UnityAction<KogamaSettingValueWrapperBase> addSkillCallback;
    private UnityAction cantAddSkillCallback;

    public SpawnRoleSkillSelectionElement() { }

    public void Initialize(string skill, SpawnRolesSkillDataManager skillDataManager, int skillCost, int spawnRoleCost, GamePassTier spawnRoleTier, KogamaSettingValueWrapperBase skillSetting, UnityAction<KogamaSettingValueWrapperBase> addSkillCallback, UnityAction cantAddSkillCallback) { }
    public void AddSkill() { }
    private void InitializeInfoButton(string skill, SpawnRolesSkillDataManager skillDataManager) { }
    private bool CanAddSkill() { return default; }
}
