using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;
using MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings.GameBoosterSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings
{
    public class GameBoosterSettingsManager
    {
        private readonly Dictionary<object, object> woData;

        public List<GameBoosterSettingWithGoldSetting> InactiveGameBoosterSettingsList { get => default; }
        public KogamaSettingWrapperBase InactiveGameBoosterSettings { get => default; }
        public List<GameBoosterSettingWithGoldSetting> ActiveSettingsList { get => default; }
        public KogamaSettingWrapperBase ActiveSettings { get => default; }

        public GameBoosterSettingsManager(Dictionary<object, object> data) { }
    }
}
