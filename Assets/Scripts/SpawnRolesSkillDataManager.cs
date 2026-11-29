using System;
using System.Collections.Generic;
using UnityEngine;

public class SpawnRolesSkillDataManager : MonoBehaviour
{
    [SerializeField]
    private List<SkillData> skillDataList;
    [SerializeField]
    private List<string> defenceSkillsList;
    [SerializeField]
    private List<string> offenceSkillsList;
    [SerializeField]
    private List<string> tacticalSkillsList;

    [Serializable]
    public struct SkillData
    {
        public string type;
        public string name;
        public string description;
        public SpawnRoleSkillIconController iconPrefab;
        public SkillSettingBase settingsPrefab;
        public float zeroValue;
    }

    public SpawnRolesSkillDataManager() { }

    public SpawnRoleSkillIconController GetImageClone(string skillType, ColorStyle iconColorStyle = ColorStyle.Gray, ColorStyle iconBackgroundColorStyle = ColorStyle.OffWhite, float imageWidth = 256f, float imageHeight = 256f) { return default; }
    public string GetNameText(string skillType) { return default; }
    public SkillSettingBase GetSkillsSettingsClone(string skillType) { return default; }
    public SkillCategory GetSkillsCategory(string skillKey) { return default; }
    public string GetSkillDescription(string skillType, object settingValue, int skillCost) { return default; }
    public float GetZeroValue(string skillType) { return default; }
    public static Color GetCostColor(int skillCost) { return default; }
    private Color GetValueColor(int skillCost) { return default; }
}
