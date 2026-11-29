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

        public override IKogamaSetting KogamaSetting { get => default; }
        public int EnumValue { get => default; }

        public KogamaSettingEnumBase(string key, int value, int min, int max, KogamaSettingsCollectionBase parent) : base(default(string), default(KogamaSettingsCollectionBase)) { }
    }
}
