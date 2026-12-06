using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public class KogamaSettingEnumBase : KogamaSettingValueWrapperBase
    {
        public readonly KogamaSettingEnum KogamaSettingEnum;

        public override IKogamaSetting KogamaSetting => KogamaSettingEnum;
        public int EnumValue => KogamaSettingEnum.EnumValue;

        public KogamaSettingEnumBase(string key, int value, int min, int max, KogamaSettingsCollectionBase parent)
            : base(key, parent)
        {
            KogamaSettingEnum = new KogamaSettingEnum(value, min, max);
        }
    }
}
