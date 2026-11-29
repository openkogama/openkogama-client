using System;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

public class WorldObjectSkillDataManager
{
    private KogamaSettingsCollectionBase skillData;

    public WorldObjectSkillDataManager() { }

    public void Initialize(KogamaSettingWrapperBase settings) { }
    public bool HasSkill(string skillKey) { return default; }
    public float GetSkillFloatValue(string skillKey) { return default; }
    public int GetSkillIntValue(string skillKey) { return default; }
}
