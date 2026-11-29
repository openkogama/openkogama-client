using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings.GameBoosterSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings.GameBoosterPrototypeSettings
{
    public static class GameBoosterPrototypeSettingsManager
    {
        public static KogamaSettingWrapperBase CreateGameBoosterSettingPrototypes() { return default; }
        public static List<GameBoosterSettingWithGoldSetting> GetSettingsSettingsList(KogamaSettingWrapperBase root) { return default; }
        public static GameBoosterSettingWithGoldSetting CreateDefaultBool(string key, KogamaSettingsCollectionBase root) { return default; }
        public static GameBoosterSettingWithGoldSetting CreateDefaultInt(int defaultVal, int minVal, int maxVal, string key, KogamaSettingsCollectionBase root) { return default; }
        private static GameBoosterSettingWithGoldSetting CreateDefaultGameBoosterSettingWithGoldSetting(string key, KogamaSettingsCollectionBase root) { return default; }
        private static KogamaSettingNumericBase<int> CreateGoldSetting(GameBoosterSettingWithGoldSetting gameBoosterSettingWithGoldSetting) { return default; }
        private static KogamaSettingNumericBase<int> CreateTimeSetting(GameBoosterSettingWithGoldSetting gameBoosterSettingWithGoldSetting) { return default; }
    }
}
