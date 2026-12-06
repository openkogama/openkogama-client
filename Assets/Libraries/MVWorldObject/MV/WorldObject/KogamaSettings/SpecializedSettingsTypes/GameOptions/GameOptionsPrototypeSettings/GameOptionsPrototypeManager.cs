using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameOptions.GameOptionsPrototypeSettings
{
    public static class GameOptionsPrototypeManager
    {
        public static KogamaSettingWrapperBase CreateOptionSettingPrototypes()
        {
            KogamaSettingsCollectionBase kogamaSettingsCollectionBase = new KogamaSettingsCollectionBase("GameOptionsRoot", null);
            KogamaSettingBoolBase kogamaSetting = new KogamaSettingBoolBase("AllowRevive", value: true, kogamaSettingsCollectionBase);
            kogamaSettingsCollectionBase.AddChild(kogamaSetting);
            return kogamaSettingsCollectionBase;
        }
    }
}
