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

        public KogamaSettingNumericBase<int> GoldPrice => (KogamaSettingNumericBase<int>)children["gsk"];
        public KogamaSettingValueWrapperBase Setting => (KogamaSettingValueWrapperBase)children["sk"];

        public GameBoosterSettingWithGoldSetting(string key, KogamaSettingsCollectionBase kogamaSettingsCollection)
            : base(key, kogamaSettingsCollection)
        {
        }

        public override void AddChild(KogamaSettingWrapperBase kogamaSetting)
        {
            if (kogamaSetting.Key != "sk" && kogamaSetting.Key != "gsk" && kogamaSetting.Key != "tsk")
            {
                throw new Exception("Only child with setting key is accepted");
            }
            base.AddChild(kogamaSetting);
        }

        public override KogamaSettingsCollectionBase CopyWithOutChildren(KogamaSettingsCollectionBase parent)
        {
            return new GameBoosterSettingWithGoldSetting(Key, parent);
        }

        public override string ToString()
        {
            return string.Format("{0}. Setting: {1} GoldSetting: {2} TimeSetting: {3}", base.ToString(), children["sk"], children["gsk"], children["tsk"]);
        }
    }
}
