using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using MV.WorldObject.KogamaSettings.KogamaSettingsCore;

namespace MV.WorldObject.KogamaSettings.KogamaSettingsCore.KogamaSettingTypes
{
    public class KogamaSettingBoolBase : KogamaSettingValueWrapperBase
    {
        public readonly KogamaSettingBool KogamaSettingBool;

        public bool ValueBool { get => default; set { } }
        public override IKogamaSetting KogamaSetting { get => default; }

        public KogamaSettingBoolBase(string key, bool value, KogamaSettingsCollectionBase parent) : base(default(string), default(KogamaSettingsCollectionBase)) { }
    }
}
