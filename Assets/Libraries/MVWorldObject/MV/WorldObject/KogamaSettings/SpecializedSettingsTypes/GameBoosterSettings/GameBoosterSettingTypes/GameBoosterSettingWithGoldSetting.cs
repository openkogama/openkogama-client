using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes;

namespace MV.WorldObject.KogamaSettings.SpecializedSettingsTypes.GameBoosterSettings.GameBoosterSettingTypes
{
    public class GameBoosterSettingWithGoldSetting : KogamaSettingsCollectionBase
    {
        public const string settingKey = "sk";
        public const string goldSettingKey = "gsk";
        public const string timeSettingKey = "tsk";

        public KogamaSettingNumericBase<int> GoldPrice { get => default; }
        public KogamaSettingValueWrapperBase Setting { get => default; }

        public GameBoosterSettingWithGoldSetting(string key, KogamaSettingsCollectionBase kogamaSettingsCollection) : base(default(string), default(KogamaSettingsCollectionBase)) { }

        public override void AddChild(KogamaSettingWrapperBase kogamaSetting) { }
        public override KogamaSettingsCollectionBase CopyWithOutChildren(KogamaSettingsCollectionBase parent) { return default; }
        public override string ToString() { return default; }
    }
}
